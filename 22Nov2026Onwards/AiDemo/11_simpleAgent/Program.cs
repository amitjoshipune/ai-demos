using System.ComponentModel;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace _11_simpleAgent
{
    internal class Program
    {
        private const string OllamaUrl = "http://127.0.0.1:11434";
        private const string ChatModel = "llama3.2:latest";

        private static async Task Main(string[] args)
        {
            IChatClient client = new OllamaApiClient(new Uri(OllamaUrl), ChatModel);

            ChatOptions options = new ChatOptions();
            options.Temperature = 0.1f;
            options.Tools = new List<AITool>
            {
                AIFunctionFactory.Create(GetTime),
                AIFunctionFactory.Create(AddNumbers),
                AIFunctionFactory.Create(LookupPolicy)
            };

            List<ChatMessage> history = new List<ChatMessage>();
            history.Add(new ChatMessage(
                ChatRole.System,
                "You are an office agent. Use tools until you can answer the full goal. "
                + "You may call several tools. Then give one short final answer covering every part."));

            Console.WriteLine("11_simpleAgent: one goal, many tool rounds. Empty line = quit.");
            Console.WriteLine("Try: What time is it, add 19 and 23, and how many leave days?");
            Console.WriteLine();

            while (true)
            {
                Console.Write("Goal: ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }

                history.Add(new ChatMessage(ChatRole.User, input));
                try
                {
                    string answer = await RunAgentAsync(client, history, options);
                    Console.WriteLine("AGENT: " + answer);
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    history.RemoveAt(history.Count - 1);
                }
            }
        }

        private static async Task<string> RunAgentAsync(
            IChatClient client,
            List<ChatMessage> history,
            ChatOptions options)
        {
            for (int round = 1; round <= 8; round++)
            {
                Console.WriteLine("  --- agent round " + round + " ---");
                ChatResponse response = await client.GetResponseAsync(history, options);
                history.AddMessages(response);

                List<FunctionCallContent> calls = new List<FunctionCallContent>();
                foreach (ChatMessage message in response.Messages)
                {
                    foreach (AIContent content in message.Contents)
                    {
                        FunctionCallContent? call = content as FunctionCallContent;
                        if (call != null)
                        {
                            calls.Add(call);
                        }
                    }
                }

                if (calls.Count == 0)
                {
                    Console.WriteLine("  stop: model produced English (no more tools)");
                    return response.Text ?? "";
                }

                foreach (FunctionCallContent call in calls)
                {
                    Console.WriteLine("  action: " + call.Name + "(" + FormatArgs(call.Arguments) + ")");

                    AIFunction? tool = FindTool(options, call.Name);
                    string result;
                    if (tool == null)
                    {
                        result = "Unknown tool '" + call.Name + "'.";
                    }
                    else
                    {
                        object? raw = await tool.InvokeAsync(
                            new AIFunctionArguments(call.Arguments ?? new Dictionary<string, object?>()));
                        result = raw != null ? raw.ToString() ?? "" : "";
                    }

                    Console.WriteLine("  observe: " + result);
                    history.Add(new ChatMessage(
                        ChatRole.Tool,
                        new AIContent[] { new FunctionResultContent(call.CallId, result) }));
                }
            }

            return "(stopped after max agent rounds)";
        }

        private static AIFunction? FindTool(ChatOptions options, string name)
        {
            if (options.Tools == null)
            {
                return null;
            }

            foreach (AITool t in options.Tools)
            {
                AIFunction? fn = t as AIFunction;
                if (fn != null && fn.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return fn;
                }
            }

            return null;
        }

        [Description("Get the current local date and time.")]
        private static string GetTime()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [Description("Add two integers and return the sum.")]
        private static int AddNumbers(
            [Description("First number")] int a,
            [Description("Second number")] int b)
        {
            return a + b;
        }

        [Description("Look up Contoso policy. Topic should be leave, laptop, or expense.")]
        private static string LookupPolicy(
            [Description("Policy topic: leave, laptop, or expense")] string topic)
        {
            string key = (topic ?? "").Trim().ToLowerInvariant();
            if (key.Contains("laptop") || key.Contains("device"))
            {
                return "Engineers get a Dell laptop. Report a lost device to IT within 4 hours.";
            }

            if (key.Contains("expense") || key.Contains("receipt") || key.Contains("meal"))
            {
                return "RULE: meal under 25 USD = no receipt. meal 25 USD or more = receipt required.";
            }

            return "Full-time employees get 18 vacation days per year. Unused days do not roll over.";
        }

        private static string FormatArgs(IDictionary<string, object?>? args)
        {
            if (args == null || args.Count == 0)
            {
                return "";
            }

            List<string> parts = new List<string>();
            foreach (KeyValuePair<string, object?> kv in args)
            {
                parts.Add(kv.Key + "=" + kv.Value);
            }

            return string.Join(", ", parts);
        }
    }
}
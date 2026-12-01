using System.ComponentModel;
using Microsoft.Extensions.AI;
using OllamaSharp;
namespace _05_toolCalling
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

            history.Add(new ChatMessage(ChatRole.System, @"You are a helpful assistant.
You help employees. Use tools for time, math, and Contoso policy. 
Then answer in 2 short sentences."));

            Console.WriteLine("Variant A: IChatClient tools. No Semantic Kernel. No MCP.");
            Console.WriteLine("Try: What time is it?");
            Console.WriteLine("     Add 19 and 23");
            Console.WriteLine("     How many leave days do we get?");
            Console.WriteLine("Empty line = quit.");
            Console.WriteLine();

            while (true)
            {
                Console.Write("You: ");

                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }

                history.Add(new ChatMessage(ChatRole.User, input.Trim()));
                //Dump("after user", history);
                try
                {
                    //ChatResponse response = await client.GetResponseAsync(history, options);
                    //Console.WriteLine("AI: " + response?.Text);
                    //Console.WriteLine();
                    //if (response != null)
                    //    history.AddMessages(response);
                    //else
                    //    history.RemoveAt(history.Count - 1);
                    string answer = await RunToolLoop(client, history, options);
                    Console.WriteLine("AI: " + answer);
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    history.RemoveAt(history.Count - 1);
                }
            }// end of while


        }// end of Main

        // Interview loop: call model → if it asked for a tool, run C# → send Tool result → call model again.
        private static async Task<string> RunToolLoop(IChatClient client,
            List<ChatMessage> history,
            ChatOptions options)
        {
            for (int round = 1; round <= 6; round++)
            {
                ChatResponse response = await client.GetResponseAsync(history, options);
                history.AddMessages(response);

                List<FunctionCallContent> calls = new List<FunctionCallContent>();

                foreach (ChatMessage message in response.Messages)
                {
                    foreach (AIContent content in message.Contents)
                    {
                        FunctionCallContent? call = content as FunctionCallContent;
                        if(call != null)
                        {
                            calls.Add(call);
                        }
                    }// end of foreach content
                }// end of foreach message

                if (calls.Count == 0)
                {
                    Console.WriteLine("  round " + round + ": final text (no tool call)");
                    Dump("after assistant", history);
                    return response.Text ?? "";
                }

                foreach (FunctionCallContent call in calls)
                {
                    // Process each function call
                    Console.WriteLine("  round " + round + ": MODEL ASKED FOR TOOL  " + call.Name + "(" + FormatArgs(call.Arguments) + ")");

                    AIFunction? tool = null;
                    if (options.Tools != null)
                    {
                        foreach (AITool t in options.Tools)
                        {
                            AIFunction? fn = t as AIFunction;
                            if (fn != null && fn.Name.Equals(call.Name , StringComparison.OrdinalIgnoreCase))
                            {
                                tool = fn;
                                break;
                            }
                        }
                    }
                    string result;
                    if (tool == null)
                    {
                        result = "Unknown tool '" + call.Name + "'.";
                    }
                    else
                    {
                        object? raw = await tool.InvokeAsync(
                            new AIFunctionArguments( call.Arguments ?? new Dictionary<string, object?>()));

                        result = raw != null ? raw.ToString() ?? "" : "";
                    }
                    Console.WriteLine("  round " + round + ": C# RETURNED  " + result);

                    history.Add(new ChatMessage(
                      Microsoft.Extensions.AI.ChatRole.Tool,
                      new AIContent[] { new FunctionResultContent(call.CallId, result) }));
                }

                Dump("after tool results", history);

            }// end of for over rounds
            return "(stopped after max tool rounds)";
        }

        [Description("Retrieves the current local date and time.")]
        private static int GetTime(string input)
        {
            Console.WriteLine($"GetTime called with input: {input}");
            return DateTime.Now.Hour;
        }// end of GetTime

        [Description("Add two integers and return the sum.")]
        private static int AddNumbers(
            [Description("First number")] int a,
            [Description("Second number")] int b)
        {
            return a + b;
        }// end of AddNumbers

        [Description("Look up Contoso policy. Topic should be leave, laptop, or expense.")]
        private static string LookupPolicy(
            [Description("Policy topic: leave, laptop, or expense")] string topic)
        {
            string key = (topic ?? "").Trim().ToLowerInvariant();
            if (key.Contains("laptop") || key.Contains("device"))
            {
                return "Engineers get a Dell laptop. Report a lost device to IT within 4 hours.";
            }

            if (key.Contains("expense") || key.Contains("receipt"))
            {
                return "Meals under 25 USD need no receipt. Flights need manager approval before booking.";
            }

            return "Full-time employees get 18 vacation days per year. Unused days do not roll over.";
        }// end of LookupPolicy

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
        }// end of FormatArgs


        private static void Dump(string title, List<ChatMessage> history)
        {
            Console.WriteLine("--- " + title + " ---");
            for (int i = 0; i < history.Count; i++)
            {
                ChatMessage m = history[i];
                Console.WriteLine("  " + i + ": [" + m.Role + "] " + Preview(m.Text ?? "", 100));
            }

            Console.WriteLine("----------------------------");
        }// end of Dump
        private static string Preview(string text, int max)
        {
            string oneLine = text.Replace("\n", " ");
            if (oneLine.Length <= max)
            {
                return oneLine;
            }

            return oneLine.Substring(0, max) + "...";
        }// end of Preview

    }// end of class
}//end of namespace
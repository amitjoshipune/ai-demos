using System.ComponentModel;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace _06_toolCallingAuto
{
    internal class Program
    {
        private const string OllamaUrl = "http://127.0.0.1:11434";
        private const string ChatModel = "llama3.2:latest";

        private static async Task Main(string[] args)
        {
            IChatClient ollama = new OllamaApiClient(new Uri(OllamaUrl), ChatModel);
            IChatClient client = ollama.AsBuilder().UseFunctionInvocation().Build();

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
                "You help employees. Use tools for time, math, and Contoso policy. Then answer in 2 short sentences."));

            Console.WriteLine("Variant A2: IChatClient + UseFunctionInvocation.");
            Console.WriteLine("Same 3 tools as 05. No RunToolLoop. No SK. No MCP.");
            Console.WriteLine("Try: Add 19 and 23  |  What time is it?  |  How many leave days?");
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

                history.Add(new ChatMessage(ChatRole.User, input));
                Dump("before GetResponseAsync", history);

                try
                {
                    ChatResponse response = await client.GetResponseAsync(history, options);
                    history.AddMessages(response);
                    Dump("after GetResponseAsync (wrapper already ran tools)", history);
                    Console.WriteLine("AI: " + (response.Text ?? ""));
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    history.RemoveAt(history.Count - 1);
                }
            }
        }// End of Main 


        [Description("Get the current local date and time.")]
        private static string GetTime()
        {
            Console.WriteLine("  [C#] GetTime()");
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [Description("Add two integers and return the sum.")]
        private static int AddNumbers(
            [Description("First number")] int a,
            [Description("Second number")] int b)
        {
            Console.WriteLine("  [C#] AddNumbers(" + a + ", " + b + ")");
            return a + b;
        }

        [Description("Look up Contoso policy. Topic should be leave, laptop, or expense.")]
        private static string LookupPolicy(
            [Description("Policy topic: leave, laptop, or expense")] string topic)
        {
            Console.WriteLine("  [C#] LookupPolicy(" + topic + ")");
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
        }

        private static void Dump(string title, List<ChatMessage> history)
        {
            Console.WriteLine("--- " + title + " ---");
            for (int i = 0; i < history.Count; i++)
            {
                Console.WriteLine("  " + i + ": [" + history[i].Role + "] " + Preview(history[i].Text ?? "", 80));
            }

            Console.WriteLine("----------------------------");
        }

        private static string Preview(string text, int max)
        {
            string oneLine = text.Replace("\n", " ");
            if (oneLine.Length <= max)
            {
                return oneLine;
            }

            return oneLine.Substring(0, max) + "...";
        }
    }// End of Program
}// End of namespace    
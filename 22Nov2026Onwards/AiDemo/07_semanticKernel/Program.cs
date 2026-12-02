using System.ComponentModel;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;

namespace _07_semanticKernel
{
    internal class Program
    {
        private const string OllamaUrl = "http://127.0.0.1:11434";
        private const string ChatModel = "llama3.2:latest";

        private static async Task Main(string[] args)
        {
            #pragma warning disable SKEXP0070
            IKernelBuilder builder = Kernel.CreateBuilder();
            builder.AddOllamaChatCompletion(ChatModel, new Uri(OllamaUrl));
            builder.Plugins.AddFromType<OfficePlugin>();
            Kernel kernel = builder.Build();
#pragma warning restore SKEXP0070
            IChatCompletionService chat = kernel.GetRequiredService<IChatCompletionService>();

            OllamaPromptExecutionSettings exec = new OllamaPromptExecutionSettings();
            exec.FunctionChoiceBehavior = FunctionChoiceBehavior.Auto();

            ChatHistory history = new ChatHistory("You help employees. Use plugins for time, math, and Contoso policy. Then answer in 2 short sentences.");
            Console.WriteLine("Variant B: Semantic Kernel plugins. No MCP. Same 3 tools as 05/06.");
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

                history.AddUserMessage(input);

                try
                {
                    ChatMessageContent reply = await chat.GetChatMessageContentAsync(history, exec, kernel);
                    history.Add(reply);
                    Console.WriteLine("AI: " + (reply.Content ?? ""));
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    history.RemoveAt(history.Count - 1);
                }
            }// End of while loop

        }// End of method Main
    }// End of class Program

    public class OfficePlugin
    {
        [KernelFunction, Description("Get the current local date and time.")]
        public string GetTime()
        {
            Console.WriteLine("  [C#] GetTime()");
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }// End of method GetTime

        [KernelFunction, Description("Add two integers and return the sum.")]
        public int AddNumbers(
            [Description("First number")] int a,
            [Description("Second number")] int b)
        {
            Console.WriteLine("  [C#] AddNumbers(" + a + ", " + b + ")");
            return a + b;
        }// End of method AddNumbers

        [KernelFunction, Description("Look up Contoso policy. Topic should be leave, laptop, or expense.")]
        public string LookupPolicy(
           [Description("Policy topic: leave, laptop, or expense")] string topic)
        {
            Console.WriteLine("  [C#] LookupPolicy(" + topic + ")");
            string key = (topic ?? "").Trim().ToLowerInvariant();
            if (key.Contains("laptop") || key.Contains("device"))
            {
                return "Engineers get a Dell laptop. Report a lost device to IT within 4 hours.";
            }

            if (key.Contains("expense") || key.Contains("receipt") || key.Contains("meal"))
            {
                return "RULE: If meal amount is less than 25 USD, no receipt. "
                    + "If meal amount is 25 USD or more, a receipt is required. "
                    + "Flights need manager approval before booking.";
            }

            return "Full-time employees get 18 vacation days per year. Unused days do not roll over.";
        }// End of method LookupPolicy
    }// End of class OfficePlugin
}// End of namespace _07_semanticKernel
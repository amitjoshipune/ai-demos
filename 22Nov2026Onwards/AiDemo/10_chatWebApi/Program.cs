
using System.ComponentModel;
using System.Threading;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace _10_chatWebApi
{
    public class Program
    {
        private const string OllamaUrl = "http://127.0.0.1:11434";
        private const string ChatModel = "llama3.2:latest";

        private static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSingleton<IChatClient>(serviceProvider =>
            {
                IChatClient ollama = new OllamaApiClient(new Uri(OllamaUrl), ChatModel);
                return ollama.AsBuilder().UseFunctionInvocation().Build();
            });

            builder.Services.AddSingleton<ChatOptions>(serviceProvider =>
            {
                ChatOptions options = new ChatOptions();
                options.Temperature = 0.1f;

                options.Tools = new List<AITool> {
                    AIFunctionFactory.Create(OfficeTools.GetTime),
                    AIFunctionFactory.Create(OfficeTools.AddNumbers),
                    AIFunctionFactory.Create(OfficeTools.LookupPolicy)
                };
                return options;
            });

            builder.Services.AddSingleton<SemaphoreSlim>(serviceProvider =>
            {
                return new SemaphoreSlim(2, 2);
            });

            WebApplication app = builder.Build();

            app.MapGet("/health", () =>
            {
                return Results.Ok(new { ok = true, model = ChatModel });
            });

            app.MapPost("/chat", async (
                ChatRequest request,
                IChatClient chat,
                ChatOptions options,
                SemaphoreSlim ollamaGate,
                CancellationToken cancellationToken) =>
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Message))
                {
                    return Results.BadRequest(new { error = "JSON body needs { \"message\": \"...\" }" });
                }

                await ollamaGate.WaitAsync(cancellationToken);
                try
                {
                    List<ChatMessage> history = new List<ChatMessage>();
                    history.Add(new ChatMessage(
                        ChatRole.System,
                        "You help employees. Use tools for time, math, and Contoso policy. Then answer in 2 short sentences."));
                    history.Add(new ChatMessage(ChatRole.User, request.Message.Trim()));

                    ChatResponse response = await chat.GetResponseAsync(history, options, cancellationToken);
                    return Results.Ok(new ChatReply { Reply = response.Text ?? "" });
                }
                finally
                {
                    ollamaGate.Release();
                }
            });

            await app.RunAsync();
        }

    }// End of class Program


    public sealed class ChatRequest
    {
        public string Message { get; set; } = "";
    }

    public sealed class ChatReply
    {
        public string Reply { get; set; } = "";
    }
    public static class OfficeTools
    {
        [Description("Get the current local date and time.")]
        public static string GetTime()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [Description("Add two integers and return the sum.")]
        public static int AddNumbers(
            [Description("First number")] int a,
            [Description("Second number")] int b)
        {
            return a + b;
        }

        [Description("Look up Contoso policy. Topic should be leave, laptop, or expense.")]
        public static string LookupPolicy(
            [Description("Policy topic: leave, laptop, or expense")] string topic)
        {
            string key = (topic ?? "").Trim().ToLowerInvariant();
            if (key.Contains("laptop") || key.Contains("device"))
            {
                return "Engineers get a Dell laptop. Report a lost device to IT within 4 hours.";
            }

            if (key.Contains("expense") || key.Contains("receipt") || key.Contains("meal"))
            {
                return "RULE: meal under 25 USD = no receipt. meal 25 USD or more = receipt required. Flights need manager approval before booking.";
            }

            return "Full-time employees get 18 vacation days per year. Unused days do not roll over.";
        }
    }

}// End of namespace _10_chatWebApi 
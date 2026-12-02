using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

namespace _08_mcpServer
{
    internal class Program
    {
        private static async Task Main(string[] args)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
            builder.Logging.AddConsole(o=>o.LogToStandardErrorThreshold = LogLevel.Trace);
            builder.Services.AddMcpServer().WithStdioServerTransport().WithToolsFromAssembly();

            await builder.Build().RunAsync();
        }
    }
    [McpServerToolType]
    public static class DeskTools
    {
        [McpServerTool, Description("Get the current local date and time.")]
        public static string GetTime()
        {
            Console.Error.WriteLine("[server] GetTime");
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [McpServerTool,Description("Add two integers and return the sum.")]
        public static int AddNumbers(
            [Description("First number")] int a,
            [Description("Second number")] int b)
        {
            Console.Error.WriteLine("[server] AddNumbers " + a + " " + b);
            return a + b;
        }

        [McpServerTool, Description("Look up Contoso policy. Topic should be leave, laptop, or expense.")]
        public static string LookupPolicy(
            [Description("Policy topic: leave, laptop, or expense")] string topic)
        {
            Console.Error.WriteLine("[server] LookupPolicy " + topic);
            string key = (topic ?? "").Trim().ToLowerInvariant();
            if (key.Contains("laptop") || key.Contains("device"))
            {
                return "Engineers get a Dell laptop. Report a lost device to IT within 4 hours.";
            }

            if (key.Contains("expense") || key.Contains("receipt") || key.Contains("meal"))
            {
                return "RULE: If meal amount is less than 25 USD, no receipt. "
                    + "If meal amount is more than 25 USD , a receipt is required. "
                    + "If meal amount is 25 USD , a receipt is required. "
                    + "Flights need manager approval before booking.";
            }

            return "Full-time employees get 18 vacation days per year. Unused days do not roll over.";
        }
    }
}
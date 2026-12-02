using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using OllamaSharp;

namespace _09_mcpClient
{
    internal class Program
    {
        private const string OllamaUrl = "http://127.0.0.1:11434";
        private const string ChatModel = "llama3.2:latest";

        private static async Task Main(string[] args)
        {
            string serverCsproj = Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory, "..", "..", "..", "..", "08_mcpServer", "08_mcpServer.csproj"));

            if (!File.Exists(serverCsproj))
            {
                throw new FileNotFoundException("Server project not found. Check the path.", serverCsproj);
            }
            else
            {
                Console.WriteLine($"Server project found at: {serverCsproj}");
            }

            Console.WriteLine("MCP client. Server: " + serverCsproj);
            Console.WriteLine("Server has NO llama3.2. Client may call Ollama after the direct tests.");
            Console.WriteLine();

            await using McpClient mcp = await McpClient.CreateAsync(new StdioClientTransport(
                new StdioClientTransportOptions
                {
                    Name = "desk",
                    Command = "dotnet",
                    Arguments = new[] { "run", "--project", serverCsproj }
                }
                ));
            IList<McpClientTool> tools = await mcp.ListToolsAsync();
            Console.WriteLine("Tools the server advertised:");

            foreach (McpClientTool t in tools)
            {
                Console.WriteLine("  " + t.Name + " — " + t.Description);
            }


            string addName = NameOf(tools, "add");
            string policyName = NameOf(tools, "policy");


            CallToolResult add = await mcp.CallToolAsync(addName,
                new Dictionary<string, object?>
                {
                    ["a"] = 19,
                    ["b"] = 23
                }
                );

            CallToolResult expense = await mcp.CallToolAsync(policyName,
                new Dictionary<string, object?>
                {
                    ["topic"] = "expense"
                }
                );
            Console.WriteLine();
            Console.WriteLine("Direct MCP calls (no LLM):");
            Console.WriteLine("  " + addName + "(19,23) => " + TextOf(add));
            Console.WriteLine("  " + policyName + "(expense) => " + TextOf(expense));
            Console.WriteLine();
            Console.WriteLine("Now llama3.2 in THIS client, tools from MCP. Empty line = quit.");
            Console.WriteLine();
        }// end of Main

        private static string TextOf(CallToolResult result)
        {
            List<string> bits = new List<string>(); 
            foreach (ContentBlock block in result.Content)
            {
                TextContentBlock? text = block as TextContentBlock;
                if (text != null)
                {
                    bits.Add(text.Text);
                }
            }

            return string.Join(" ", bits);
        }// end of TextOf

        private static string NameOf(IList<McpClientTool> tools, string fragment)
        {
            foreach (McpClientTool t in tools)
            {
                if (t.Name.Contains(fragment, StringComparison.OrdinalIgnoreCase))
                {
                    return t.Name;
                }
            }
            throw new InvalidOperationException("No tool name contains '" + fragment + "'.");
        }// end of NameOf
    }// end of class Program
}// End of namespace _09_mcpClient
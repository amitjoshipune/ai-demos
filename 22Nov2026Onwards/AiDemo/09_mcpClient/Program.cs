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

            foreach(McpClientTool t in tools)
            {
                Console.WriteLine("  " + t.Name + " — " + t.Description);
            }

        }// end of Main
    }// end of class Program
}// End of namespace _09_mcpClient
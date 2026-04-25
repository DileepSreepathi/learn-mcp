using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Client;
using System.Text.Json;



Console.WriteLine("🚀 Starting MCP C# Client...");

try
{
    var builder = Host.CreateApplicationBuilder(args);

        builder.Configuration
        .AddEnvironmentVariables()
        .AddUserSecrets<Program>();

    var clientTransport = new StdioClientTransport(new()
    {
        Name = "Calculator Server",
        Command = "dotnet",
        Arguments = ["run", "--project", "/Users/dileepsreepathi/Work_stuff/AI/MCP/McpCalServer/McpCalServer.csproj"]
    });

     Console.WriteLine("📡 Connecting to MCP server...");

    // Create and connect the MCP client
    await using var mcpClient = await McpClient.CreateAsync(clientTransport);

    Console.WriteLine("✅ Connected to MCP server successfully!");

     // List available tools
    Console.WriteLine("\n📋 Listing available tools:");
    var tools = await mcpClient.ListToolsAsync();
    foreach (var tool in tools)
    {
        Console.WriteLine($"  - {tool.Name}: {tool.Description}");
    }
    // Test calculator operations
    Console.WriteLine("\n🧮 Testing Calculator Operations:");

     // Addition
    var addResult = await mcpClient.CallToolAsync(
        "add",
        new Dictionary<string, object?>() { ["a"] = 5, ["b"] = 8 },
        cancellationToken: CancellationToken.None
    );
    Console.WriteLine($"Add 5 + 8 = {ExtractTextResult(addResult)}");

     // Help
    var helpResult = await mcpClient.CallToolAsync(
        "help",
        new Dictionary<string, object?>(),
        cancellationToken: CancellationToken.None
    );
    Console.WriteLine($"\n📖 Help Information:");
    Console.WriteLine(ExtractTextResult(helpResult));

     // List resources if available
    try
    {
        Console.WriteLine("\n📄 Listing available resources:");
        var resources = await mcpClient.ListResourcesAsync();
        foreach (var resource in resources)
        {
            Console.WriteLine($"  - {resource.Name}: {resource.Description}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("  No resources available or error listing resources: " + ex.Message);
    }

    Console.WriteLine("\n✨ Client operations completed successfully!");
}
catch(Exception ex)
{
     Console.WriteLine($"❌ Error running MCP client: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
}

static string ExtractTextResult(object result)
{
    try
    {
        if (result is IEnumerable<object> contentList)
        {
            foreach (var content in contentList)
            {
                if (content is IDictionary<string, object> contentDict &&
                    contentDict.TryGetValue("text", out var text))
                {
                    return text?.ToString() ?? "No text content";
                }
            }
        }
        
        // Fallback: try to serialize the entire result
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }
    catch
    {
        return result?.ToString() ?? "No result";
    }
}

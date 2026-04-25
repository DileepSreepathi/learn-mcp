using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using OpenAI;
using System.ClientModel;
using System.Text.Json;

// Connect to Ollama via its OpenAI-compatible API
var openAiClient = new OpenAIClient(new ApiKeyCredential("ollama"), new OpenAIClientOptions
{
    Endpoint = new Uri("http://localhost:11434/v1")
});

IChatClient client = new ChatClientBuilder(openAiClient.GetChatClient("llama3.2:latest").AsIChatClient())
    .UseFunctionInvocation()
    .Build();

var clientTransport = new StdioClientTransport(new()
{
         Name = "Calculator Server",
        Command = "dotnet",
        Arguments = ["run", "--project", "/Users/dileepsreepathi/Work_stuff/AI/MCP/McpCalServer/McpCalServer.csproj"]
});

Console.WriteLine("Setting up stdio transport");

await using var mcpClient = await McpClient.CreateAsync(clientTransport);

Console.WriteLine("Listing tools");
var mcpTools = await mcpClient.ListToolsAsync();
foreach (var tool in mcpTools)
{
    Console.WriteLine($"Connected to server with tools: {tool.Name}");
    Console.WriteLine($"Tool description: {tool.Description}");
}

// Use MCP tools directly — McpClientTool implements AITool
var chatOptions = new ChatOptions
{
    Tools = [.. mcpTools]
};

var userMessage = "add 2 and 4";
Console.WriteLine($"User: {userMessage}");

var response = await client.GetResponseAsync(userMessage, chatOptions);

// Check if any tool calls were made
foreach (var message in response.Messages)
{
    foreach (var content in message.Contents)
    {
        if (content is FunctionCallContent functionCall)
        {
            Console.WriteLine($"[TOOL CALLED] {functionCall.Name}({string.Join(", ", functionCall.Arguments?.Select(a => $"{a.Key}={a.Value}") ?? [])})");
        }
        else if (content is FunctionResultContent functionResult)
        {
            Console.WriteLine($"[TOOL RESULT] {functionResult.Result}");
        }
    }
}

Console.WriteLine($"Assistant: {response.Text}");
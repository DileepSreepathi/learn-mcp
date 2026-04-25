using System.ComponentModel;
using ModelContextProtocol.Server;

var builder = WebApplication.CreateBuilder(args);

builder.Services
       .AddMcpServer()
       .WithHttpTransport(o => o.Stateless = true)
       .WithTools<Tools>();

builder.Services.AddHttpClient();

var app = builder.Build();

app.MapMcp("/mcp");

app.Run();


[McpServerToolType]
public sealed class Tools
{
    [McpServerTool, Description("Add two numbers together.")]
    public async Task<string> AddNumbers(
        [Description("The first number")] int a,
        [Description("The second number")] int b)
    {
        return await Task.FromResult((a + b).ToString());
    }

}


using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;


var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(
    consoleLogOptions =>
    {
        consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
    }
);
builder.Services
        .AddMcpServer()
        .WithStdioServerTransport()
        .WithToolsFromAssembly();
await builder.Build().RunAsync();


[McpServerToolType]
public static class CalculatorTool
{
    [McpServerTool, Description("Add two numbers")]
    public static string Add(int a , int b) => $"Sum {a +b}";

    [McpServerTool, Description("Help tool")]
    public static string Help() => $"it is simple help tool";
}
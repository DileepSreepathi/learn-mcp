#:package ModelContextProtocol@1.2.0
#:package Microsoft.Extensions.Hosting@9.0.4

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<WeatherTools>();

await builder.Build().RunAsync();

[McpServerToolType]
public class WeatherTools
{
    [McpServerTool, Description("Gets current weather for a location")]
    public static async Task<string> GetWeather(string location)
    {
        // This would normally call a weather API
        await Task.Delay(100); // Simulate API call
        return $"Weather in {location}: 72.5°F, Sunny";
    }
}∏
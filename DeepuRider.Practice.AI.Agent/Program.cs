using DeepuRider.Practice.AI.Agent.Core.Services;
using DeepuRider.Practice.AI.Agent.Core.Services.Tools;
using Microsoft.SemanticKernel;
using ModelContextProtocol.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<McpClient>(sp =>
{
    // Blocking here is fine ONLY because this runs once at startup, not per-request
    return McpClient.CreateAsync(
        new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri("https://localhost:7077")
        })).GetAwaiter().GetResult();
});

builder.Services.AddSingleton<IList<KernelFunction>>(sp =>
{
    var mcpClient = sp.GetRequiredService<McpClient>();
    var tools = mcpClient.ListToolsAsync().GetAwaiter().GetResult();
    return tools.Select(t => t.AsKernelFunction()).ToList();
});


builder.Services.AddScoped<Kernel>(sp =>
{
    var kernelBuilder = Kernel.CreateBuilder();

    var config = sp.GetRequiredService<IConfiguration>();
    var apiKey = config["OpenAI:ApiKey"];

    kernelBuilder.AddOpenAIChatCompletion("gpt-4o-mini", apiKey);

    var kernel = kernelBuilder.Build();

    var mcpTools = sp.GetRequiredService<IList<KernelFunction>>();
    kernel.Plugins.AddFromFunctions("OrderTools", mcpTools);

    return kernel;

    //kernelBuilder.AddOllamaChatCompletion(
    //modelId: "llama3.2",                    // or "qwen2.5:32b", "phi4"
    //endpoint: new Uri("http://localhost:11434"));
    //kernelBuilder.Plugins.AddFromType<PluginTools>(nameof(PluginTools));
});

builder.Services.AddScoped<AIAgentService>();
builder.Services.AddScoped<PluginTools>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

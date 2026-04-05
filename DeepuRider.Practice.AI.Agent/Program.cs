using DeepuRider.Practice.AI.Agent.Core.Services;
using DeepuRider.Practice.AI.Agent.Core.Services.Tools;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<Kernel>(sp =>
{
    var kernelBuilder = Kernel.CreateBuilder();

    var config = sp.GetRequiredService<IConfiguration>();
    var apiKey = config["OpenAI:ApiKey"];

    // kernelBuilder.AddOpenAIChatCompletion("gpt-4o-mini", apiKey);
    kernelBuilder.AddOllamaChatCompletion(
    modelId: "llama3.2",                    // or "qwen2.5:32b", "phi4"
    endpoint: new Uri("http://localhost:11434"));
    kernelBuilder.Plugins.AddFromType<PluginTools>(nameof(PluginTools));

    return kernelBuilder.Build();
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

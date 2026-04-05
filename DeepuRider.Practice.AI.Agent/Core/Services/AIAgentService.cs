using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DeepuRider.Practice.AI.Agent.Core.Services
{
    public class AIAgentService
    {
        private readonly Kernel _kernel;

        public AIAgentService(Kernel kernel)
        {
            _kernel = kernel;
        }

        public async Task<string> Execute(string prompt)
        {

            var chatService = _kernel.GetRequiredService<IChatCompletionService>();
            var history = new ChatHistory();

            history.AddUserMessage(prompt);
            var settings = new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()   // Auto tool calling + invocation
            };

            var result = await chatService.GetChatMessageContentAsync(history, settings, _kernel);

            history.Add(result);
            return result?.Content ?? "No Response";
        }

        public async Task<string> ExecuteOllama(string prompt)
        {

            var chatService = _kernel.GetRequiredService<IChatCompletionService>();
            var history = new ChatHistory();

            history.AddUserMessage(prompt);
            var settings = new OllamaPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
                Temperature = 0,
                TopP = (float)0.1,
            };

            var result = await chatService.GetChatMessageContentAsync(history, settings, _kernel);

            history.Add(result);
            return result?.Content ?? "No Response";
        }
    }
}

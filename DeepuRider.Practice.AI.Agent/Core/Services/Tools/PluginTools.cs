using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace DeepuRider.Practice.AI.Agent.Core.Services.Tools
{
    public class PluginTools
    {
        [KernelFunction("test_method")]
        [Description("Test utility method for validating plugin/tool invocation. Use this to verify that the system can successfully call a tool.")]
        [return: Description("Returns a static confirmation message indicating the tool was executed successfully.")]
        public async Task<string> TestMethodAsync()
        {
            return await Task.FromResult("Tool executed successfully: TestMethodAsync response.");
        }
    }
}

using DeepuRider.Practice.AI.Agent.Core.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DeepuRider.Practice.AI.Agent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgentController : ControllerBase
    {
        private readonly AIAgentService _aIAgentService;

        public AgentController(AIAgentService aIAgentService)
        {
            _aIAgentService = aIAgentService;
        }

        [HttpPost("ExecutePrompt")]
        public async Task<string> ExecutePrompt([FromBody]AIPrompt prompt) 
        {
            return await _aIAgentService.ExecuteOllama(prompt.Prompt);
        }
    }

    public class AIPrompt 
    {
        [Required]
        public required string Prompt { get; set; }
    }
}

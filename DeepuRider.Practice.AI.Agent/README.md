# DeepuRider Practice AI Agent

A .NET 10 web API application that integrates with AI models using Microsoft Semantic Kernel, with support for both OpenAI and local Ollama models.

## Overview

This project demonstrates the implementation of an AI Agent that can execute prompts and leverage plugin tools for extended functionality. It's built as an ASP.NET Core Web API that exposes endpoints for interacting with AI models.

## Features

- **Semantic Kernel Integration**: Leverages Microsoft Semantic Kernel for orchestrating AI operations
- **Multi-Model Support**: 
  - OpenAI integration (GPT-4o-mini)
  - Local Ollama support (llama3.2, Qwen2.5, Phi4, and others)
- **Plugin Tools**: Extensible tool system through semantic kernel plugins
- **Async Operations**: Fully asynchronous API endpoints
- **Auto Function Calling**: Automatic tool invocation based on model requirements
- **OpenAPI Documentation**: Built-in API exploration with OpenAPI support

## Project Structure

```
DeepuRider.Practice.AI.Agent/
├── Controllers/
│   └── AgentController.cs          # API endpoints for prompt execution
├── Core/
│   └── Services/
│       ├── AIAgentService.cs       # Main AI execution logic
│       └── Tools/
│           └── PluginTools.cs      # Extensible plugin tools
├── Program.cs                       # Application startup and configuration
├── WeatherForecast.cs              # Sample data model
└── DeepuRider.Practice.AI.Agent.csproj
```

## Prerequisites

- .NET 10 SDK
- For Ollama support: [Ollama](https://ollama.ai) installed and running on `http://localhost:11434`
- For OpenAI support: Valid OpenAI API key

## Dependencies

- `Microsoft.SemanticKernel` (v1.74.0)
- `Microsoft.SemanticKernel.Connectors.Ollama` (v1.74.0-alpha)
- `Microsoft.AspNetCore.OpenApi` (v10.0.2)

## Configuration

### OpenAI Setup
To use OpenAI models, set your API key in user secrets or environment variables:

```powershell
dotnet user-secrets set "OpenAI:ApiKey" "your-api-key"
```

### Ollama Setup
1. Install and start Ollama
2. Pull a model: `ollama pull llama3.2`
3. Ollama will be available at `http://localhost:11434`

## API Endpoints

### Execute Prompt

**POST** `/api/agent/ExecutePrompt`

Executes a prompt using the configured AI model.

**Request Body:**
```json
{
  "prompt": "Your prompt here"
}
```

**Response:**
```
{
  "result": "AI model response"
}
```

**Example:**
```bash
curl -X POST http://localhost:5000/api/agent/ExecutePrompt \
  -H "Content-Type: application/json" \
  -d '{"prompt":"What is the weather today?"}'
```

## Getting Started

1. **Clone or open the project**
   ```powershell
   cd DeepuRider.Practice.AI.Agent
   ```

2. **Configure your AI model**
   - For Ollama: Ensure Ollama is running locally
   - For OpenAI: Set up your API key

3. **Build the project**
   ```powershell
   dotnet build
   ```

4. **Run the application**
   ```powershell
   dotnet run
   ```

5. **Access the API**
   - API endpoints: `http://localhost:5000/api/agent`
   - OpenAPI docs: `http://localhost:5000/openapi/v1.json` (in development mode)

## Services

### AIAgentService

Core service for executing prompts with AI models.

- **Execute(string prompt)**: Execute prompt using OpenAI
- **ExecuteOllama(string prompt)**: Execute prompt using local Ollama instance

Both methods support automatic function calling through plugins and return the AI model's response.

### PluginTools

Extensible plugin system for custom tools and capabilities available to the AI model.

## Development

- **Language**: C#
- **Framework**: ASP.NET Core (.NET 10)
- **Nullable Reference Types**: Enabled
- **Implicit Usings**: Enabled

## Notes

- The application is configured to use Ollama by default (set in `Program.cs`)
- OpenAI integration is available but commented out
- Plugin tools are automatically registered and made available to the AI model via Semantic Kernel
- The AI service uses temperature=0 and TopP=0.1 for Ollama for more deterministic responses

## Future Enhancements

- Add more plugin tools for various capabilities
- Implement conversation history/memory
- Add support for additional AI model providers
- Implement response caching
- Add authentication and authorization
- Create comprehensive test suite

## License

This is a practice project for learning and experimentation purposes.

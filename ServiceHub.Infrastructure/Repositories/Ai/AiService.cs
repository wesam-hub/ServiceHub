using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using ServiceHub.Application.DTOS;
using ServiceHub.Application.Interfaces;
using ServiceHub.Application.Interfaces.Ai;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceHub.Infrastructure.AI
{
    public class AiService : IAiService
    {
        private readonly IConfiguration _configuration;

        public AiService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<AiRequestAnalysisDto> AnalyzeRequestAsync(
            string title,
            string description)
        {
            var apiKey =
                _configuration["OpenAI:ApiKey"];

            var model =
                _configuration["OpenAI:Model"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "OpenAI API key is not configured.");
            }

            if (string.IsNullOrWhiteSpace(model))
            {
                throw new InvalidOperationException(
                    "OpenAI model is not configured.");
            }

            var client =
                new ChatClient(
                    model,
                    apiKey);

            var prompt =
                "Analyze this IT service request.\n\n" +
                "Title:\n" +
                title +
                "\n\nDescription:\n" +
                description +
                "\n\nReturn JSON only in this format:\n" +
                "{\n" +
                "  \"suggestedRequestType\": \"\",\n" +
                "  \"summary\": \"\"\n" +
                "}\n" +
                "Do not return markdown.";

            ChatCompletion completion =
                await client.CompleteChatAsync(prompt);

            var responseText =
                completion.Content[0].Text;

            var result =
                JsonSerializer.Deserialize<AiRequestAnalysisDto>(
                    responseText,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (result == null)
            {
                throw new InvalidOperationException(
                    "AI returned an invalid response.");
            }

            return result;
        }
    }
}
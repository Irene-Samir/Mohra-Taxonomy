using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using El_3ear.Helpers;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace El_3ear.Services
{
    public class OpenRouterService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenRouterSettings _settings;
        private readonly AppDbContext _context;
        

        public OpenRouterService(
      HttpClient httpClient,
      IOptions<OpenRouterSettings> options,
      AppDbContext context)
        {
            _httpClient = httpClient;
            _settings = options.Value;
            _context = context;
        }
        public async Task<string> GetResponseAsync(int chatSessionId, string question)
        {
            // كل رسائل المحادثة
            var history = await _context.ChatHistories
                .Where(c => c.ChatSessionId == chatSessionId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            var messages = new List<object>
            {
                new
                {
                    role = "system",
                    content =
                        "You are an AI zoology assistant. " +
                        "Answer only questions related to animals, taxonomy, habitats, anatomy, evolution and biology."
                }
            };

            // إضافة المحادثات السابقة
            foreach (var chat in history)
            {
                messages.Add(new
                {
                    role = "user",
                    content = chat.Question
                });

                messages.Add(new
                {
                    role = "assistant",
                    content = chat.Answer
                });
            }

            // السؤال الحالي
            messages.Add(new
            {
                role = "user",
                content = question
            });

            var body = new
            {
                model = _settings.Model,
                messages = messages,
                max_tokens = 300,
                temperature = 0.3
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_settings.BaseUrl}/chat/completions");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _settings.ApiKey);

            request.Headers.Add("HTTP-Referer", "https://localhost");

            request.Headers.Add("X-Title", "El-3ear");

            request.Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(error);
            }

            var json = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString()!;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AITask.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AITask.Controllers
{
    public class ChatController : Controller
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string SessionKey = "ChatHistory";

        [HttpGet]
        public IActionResult Index()
        {
            var model = new ChatMessage();

            // Load history from session if present
            var json = HttpContext.Session.GetString(SessionKey);
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    model.History = JsonSerializer.Deserialize<List<MessageEntry>>(json) ?? new List<MessageEntry>();
                }
                catch
                {
                    model.History = new List<MessageEntry>();
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ChatMessage model)
        {
            model ??= new ChatMessage();

            if (string.IsNullOrWhiteSpace(model.UserMessage))
            {
                ModelState.AddModelError(nameof(model.UserMessage), "Please enter a message.");
                // reload history to redisplay
                var existing = HttpContext.Session.GetString(SessionKey);
                if (!string.IsNullOrEmpty(existing))
                {
                    model.History = JsonSerializer.Deserialize<List<MessageEntry>>(existing) ?? new List<MessageEntry>();
                }
                return View(model);
            }

            // Load existing history (or create new)
            var history = new List<MessageEntry>();
            var histJson = HttpContext.Session.GetString(SessionKey);
            if (!string.IsNullOrEmpty(histJson))
            {
                try
                {
                    history = JsonSerializer.Deserialize<List<MessageEntry>>(histJson) ?? new List<MessageEntry>();
                }
                catch
                {
                    history = new List<MessageEntry>();
                }
            }

            // Append user message to history
            history.Add(new MessageEntry { Role = "user", Content = model.UserMessage });

            //var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            //var apiKey = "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";
            var apiKey = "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";
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                model.Response = "OpenAI API key is not configured. Set the environment variable OPENAI_API_KEY.";
                model.History = history;
                // save user message so it's preserved
                HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(history));
                return View(model);
            }

            try
            {
                var payload = new
                {
                    model = "gpt-4.1-mini",
                    messages = new object[]
                    {
                        new { role = "developer", content = "You are a helpful assistant." }
                    }
                };

                // Build messages array from history so the model sees the full conversation
                var messagesList = new List<object>
                {
                    new { role = "developer", content = "You are a helpful assistant." }
                };
                foreach (var m in history)
                {
                    messagesList.Add(new { role = m.Role, content = m.Content });
                }

                var fullPayload = new
                {
                    model = "gpt-4.1-mini",
                    messages = messagesList
                };

                var json = JsonSerializer.Serialize(fullPayload);
                using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using var response = await _httpClient.SendAsync(request);
                var responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    model.Response = $"Error calling OpenAI API: {(int)response.StatusCode} {response.ReasonPhrase}\n{responseText}";
                    model.History = history;
                    HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(history));
                    return View(model);
                }

                using var doc = JsonDocument.Parse(responseText);
                var root = doc.RootElement;

                string assistantText = null;
                if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var first = choices[0];
                    if (first.TryGetProperty("message", out var message) && message.TryGetProperty("content", out var content))
                    {
                        assistantText = content.GetString();
                    }
                    else if (first.TryGetProperty("text", out var textFallback))
                    {
                        assistantText = textFallback.GetString();
                    }
                }

                if (string.IsNullOrEmpty(assistantText))
                {
                    model.Response = "No assistant response returned from OpenAI API.";
                    model.History = history;
                    HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(history));
                    return View(model);
                }

                // Append assistant reply to history and persist
                history.Add(new MessageEntry { Role = "assistant", Content = assistantText });
                HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(history));

                model.Response = assistantText;
                model.History = history;

                // CLEAR the textbox so the input is empty after a successful send
                model.UserMessage = string.Empty;
                ModelState.Clear();
            }
            catch (Exception ex)
            {
                model.Response = $"Exception while calling OpenAI API: {ex.Message}";
                model.History = history;
                HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(history));
            }

            return View(model);
        }
    }
}
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace VeterinerKlinigi.Services;

// API anahtarı yalnızca sunucuda kullanılır. Model, yerel araçları doğrudan çalıştıramaz.
public static class GroqChatService
{
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(45) };
    public static async Task<JsonElement> CompleteAsync(string key, List<object> messages, object[] tools, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        request.Content = JsonContent.Create(new { model = "openai/gpt-oss-20b", messages, tools, tool_choice = "auto", reasoning_effort = "low", max_completion_tokens = 1400 });
        using var response = await Client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException("AI hizmeti isteği başarısız.", null, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        return doc.RootElement.GetProperty("choices")[0].GetProperty("message").Clone();
    }
}

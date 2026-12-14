using System.Net.Http.Json;

namespace RagApp.Api;

public sealed class OllamaClient : IEmbeddingGenerator, IAnswerGenerator
{
    private readonly HttpClient _http;
    private readonly string _chatModel;
    private readonly string _embeddingModel;

    public OllamaClient(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _chatModel = configuration["Ollama:ChatModel"]!;
        _embeddingModel = configuration["Ollama:EmbeddingModel"]!;
    }

    public async Task<float[]> EmbedAsync(string text)
    {
        var response = await _http.PostAsJsonAsync("api/embed", new { model = _embeddingModel, input = text });
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();
        return result?.Embeddings.FirstOrDefault()
            ?? throw new InvalidOperationException("Ollama returned no embedding.");
    }

    public async Task<string> GenerateAsync(string prompt)
    {
        var response = await _http.PostAsJsonAsync("api/chat", new
        {
            model = _chatModel,
            messages = new[] { new { role = "user", content = prompt } },
            stream = false
        });
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
        return result?.Message.Content
            ?? throw new InvalidOperationException("Ollama returned no answer.");
    }

    private sealed record EmbeddingResponse(float[][] Embeddings);
    private sealed record ChatResponse(ChatMessage Message);
    private sealed record ChatMessage(string Content);
}

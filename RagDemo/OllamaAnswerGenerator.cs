using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace RagDemo;

public sealed class OllamaAnswerGenerator(HttpClient httpClient, IConfiguration configuration)
{
    public async Task<string> GenerateAsync(
        string question,
        IReadOnlyList<ChatTurn> history,
        IReadOnlyList<SourceCitation> sources,
        CancellationToken cancellationToken)
    {
        var baseUrl = configuration["Rag:OllamaUrl"] ?? "http://localhost:11434";
        var model = configuration["Rag:OllamaModel"] ?? "qwen2.5:0.5b";

        var context = sources.Count == 0
            ? "No relevant document excerpts were found."
            : string.Join("\n", sources.Select(source => $"[{source.Document}] {source.Excerpt}"));

        var recentTurns = history.TakeLast(6).ToList();
        var conversation = recentTurns.Count == 0
            ? "None."
            : string.Join("\n", recentTurns.Select(turn => $"{turn.Role}: {turn.Content}"));

        var prompt = $"""
            You are a helpful assistant that answers questions based solely on provided document excerpts.
            You MUST NOT invent or assume any information not in the documents.
            If the documents do not contain information needed to answer the question, respond with ONLY: "I could not find this information in the available documents."
            When answering, always cite which document the information came from.

            Document excerpts:
            {context}

            Recent conversation:
            {conversation}

            User question: {question}
            Answer:
            """;

        using var response = await httpClient.PostAsJsonAsync(
            $"{baseUrl.TrimEnd('/')}/api/generate",
            new GenerateRequest(model, prompt),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<GenerateResponse>(cancellationToken);
        if (string.IsNullOrWhiteSpace(result?.Response))
        {
            return "I could not find this information in the available documents.";
        }

        return result.Response.Trim();
    }

    private sealed record GenerateRequest(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("prompt")] string Prompt,
        [property: JsonPropertyName("stream")] bool Stream = false,
        [property: JsonPropertyName("think")] bool Think = false);

    private sealed record GenerateResponse([property: JsonPropertyName("response")] string Response);
}

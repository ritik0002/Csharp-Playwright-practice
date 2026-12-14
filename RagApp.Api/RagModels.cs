namespace RagApp.Api;

public sealed record RagSource(string DocumentName, string Text);

public sealed record RagAnswer(string Answer, IReadOnlyList<RagSource> Sources);

public interface IEmbeddingGenerator
{
    Task<float[]> EmbedAsync(string text);
}

public interface IAnswerGenerator
{
    Task<string> GenerateAsync(string prompt);
}

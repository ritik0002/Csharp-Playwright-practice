namespace RagApp.Api;

public sealed class RagService
{
    private const double MinimumRelevance = 0.25;
    private readonly IEmbeddingGenerator _embeddings;
    private readonly IAnswerGenerator _answers;
    private readonly List<(RagSource Source, float[] Embedding)> _documents = [];

    public RagService(IEmbeddingGenerator embeddings, IAnswerGenerator answers)
    {
        _embeddings = embeddings;
        _answers = answers;
    }

    public async Task AddDocumentAsync(string name, string text)
    {
        var embedding = await _embeddings.EmbedAsync(text);
        _documents.Add((new RagSource(name, text), embedding));
    }

    public async Task<RagAnswer> AskAsync(string question)
    {
        var questionEmbedding = await _embeddings.EmbedAsync(question);
        var sources = _documents
            .Select(document => new
            {
                document.Source,
                Score = Similarity(questionEmbedding, document.Embedding)
            })
            .Where(document => document.Score >= MinimumRelevance)
            .OrderByDescending(document => document.Score)
            .Take(3)
            .Select(document => document.Source)
            .ToArray();

        if (sources.Length == 0)
        {
            return new RagAnswer("I don't know based on the documents.", sources);
        }

        var context = string.Join("\n", sources.Select(source => $"{source.DocumentName}: {source.Text}"));
        var prompt = $"Answer using only these sources. Cite the source name.\n\n{context}\n\nQuestion: {question}";
        var answer = await _answers.GenerateAsync(prompt);

        return new RagAnswer(answer, sources);
    }

    private static double Similarity(float[] left, float[] right)
    {
        var dot = left.Zip(right, (a, b) => a * b).Sum();
        var leftSize = Math.Sqrt(left.Sum(value => value * value));
        var rightSize = Math.Sqrt(right.Sum(value => value * value));
        return leftSize == 0 || rightSize == 0 ? 0 : dot / (leftSize * rightSize);
    }
}

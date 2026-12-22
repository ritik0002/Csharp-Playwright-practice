using System.Text.RegularExpressions;

namespace RagDemo;

public sealed class KnowledgeBase
{
    private readonly object _gate = new();
    private readonly List<KnowledgeChunk> _chunks = [];
    private readonly Dictionary<string, string> _documents = new(StringComparer.Ordinal);

    public KnowledgeBase()
    {
        AddDocument("return-policy.md", "Returns and refunds\nCustomers may return unused items within 30 days of delivery. Refunds are sent to the original payment method within 5 business days after the return is received.");
        AddDocument("shipping.md", "Shipping options\nStandard shipping takes 3 to 5 business days. Express shipping takes 1 to 2 business days. Orders over $50 qualify for free standard shipping.");
    }

    public DocumentSummary AddDocument(string name, string content)
    {
        var id = Guid.NewGuid().ToString("N");
        var chunks = Regex.Split(content, @"\r?\n\s*\r?\n")
            .Select(chunk => chunk.Trim())
            .Where(chunk => chunk.Length > 0)
            .ToArray();

        lock (_gate)
        {
            _documents.Add(id, name);
            foreach (var chunk in chunks)
            {
                _chunks.Add(new KnowledgeChunk(id, name, chunk));
            }
        }

        return new DocumentSummary(id, name);
    }

    public IReadOnlyList<DocumentSummary> ListDocuments()
    {
        lock (_gate)
        {
            return _documents.Select(document => new DocumentSummary(document.Key, document.Value)).ToArray();
        }
    }

    public IReadOnlyList<SourceCitation> Search(string query)
    {
        var terms = Tokenize(query).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (terms.Count == 0)
        {
            return [];
        }

        lock (_gate)
        {
            var matches = _chunks
                .Select(chunk => new
                {
                    Chunk = chunk,
                    Score = Tokenize(chunk.Content).Distinct(StringComparer.OrdinalIgnoreCase).Count(terms.Contains)
                })
                .Where(result => result.Score > 0)
                .ToArray();

            if (matches.Length == 0)
            {
                return [];
            }

            var bestScore = matches.Max(result => result.Score);
            return matches
                .Where(result => result.Score == bestScore)
                .OrderBy(result => result.Chunk.DocumentName, StringComparer.OrdinalIgnoreCase)
                .Take(3)
                .Select(result => new SourceCitation(result.Chunk.DocumentName, result.Chunk.Content))
                .ToArray();
        }
    }

    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "are", "for", "how", "policies", "policy", "the", "what", "when", "where", "which", "who", "why"
    };

    private static IEnumerable<string> Tokenize(string text) =>
        Regex.Matches(text.ToLowerInvariant(), @"[a-z0-9]{2,}")
            .Select(match => NormalizeTerm(match.Value))
            .Where(term => term.Length > 2 && !StopWords.Contains(term));

    private static string NormalizeTerm(string term)
    {
        if (term.EndsWith("ies", StringComparison.Ordinal) && term.Length > 4)
        {
            return string.Concat(term.AsSpan(0, term.Length - 3), "y");
        }

        if (term.EndsWith('s')
            && !term.EndsWith("ss", StringComparison.Ordinal)
            && !term.EndsWith("us", StringComparison.Ordinal)
            && !term.EndsWith("is", StringComparison.Ordinal)
            && term.Length > 3)
        {
            return term[..^1];
        }

        return term;
    }
}

public sealed class ExtractiveAnswerGenerator
{
    public string Generate(IReadOnlyList<SourceCitation> sources) => sources.Count == 0
        ? "I couldn't find that information in the available documents. Try asking about returns, refunds, or shipping."
        : string.Join(" ", sources.Select(source => source.Excerpt));
}

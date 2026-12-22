namespace RagDemo;

public sealed record ChatTurn(string Role, string Content);

public sealed record ChatRequest(string Message, IReadOnlyList<ChatTurn>? History);

public sealed record SourceCitation(string Document, string Excerpt);

public sealed record ChatResponse(string Answer, IReadOnlyList<SourceCitation> Sources);

public sealed record DocumentSummary(string Id, string Name);

internal sealed record KnowledgeChunk(string DocumentId, string DocumentName, string Content);

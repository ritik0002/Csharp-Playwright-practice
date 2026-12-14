namespace RagApp.Api;

public sealed record AddDocumentRequest(string Name, string Content);

public sealed record AskRequest(string Question);

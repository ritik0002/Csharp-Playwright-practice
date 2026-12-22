using System.Text;
using System.Text.Json;
using RagDemo;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<KnowledgeBase>();
builder.Services.AddSingleton<ExtractiveAnswerGenerator>();
builder.Services.AddHttpClient<OllamaAnswerGenerator>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(5);
});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new { status = "ready" }));
app.MapGet("/api/documents", (KnowledgeBase knowledgeBase) => Results.Ok(knowledgeBase.ListDocuments()));

app.MapPost("/api/documents", async (IFormFile file, KnowledgeBase knowledgeBase, CancellationToken cancellationToken) =>
{
    var extension = Path.GetExtension(file.FileName);
    if (!string.Equals(extension, ".txt", StringComparison.OrdinalIgnoreCase)
        && !string.Equals(extension, ".md", StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest(new { error = "Upload a .txt or .md file." });
    }

    if (file.Length == 0 || file.Length > 100_000)
    {
        return Results.BadRequest(new { error = "The document must be between 1 byte and 100 KB." });
    }

    using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
    var content = await reader.ReadToEndAsync(cancellationToken);
    if (string.IsNullOrWhiteSpace(content))
    {
        return Results.BadRequest(new { error = "The uploaded document is empty." });
    }

    var document = knowledgeBase.AddDocument(Path.GetFileName(file.FileName), content);
    return Results.Created($"/api/documents/{document.Id}", document);
}).DisableAntiforgery();

app.MapPost("/api/chat", async (
    ChatRequest request,
    KnowledgeBase knowledgeBase,
    ExtractiveAnswerGenerator extractiveGenerator,
    OllamaAnswerGenerator ollamaGenerator,
    IConfiguration configuration,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new { error = "Enter a question." });
    }

    var sources = knowledgeBase.Search(request.Message);
    var answerMode = configuration["Rag:GenerationMode"] ?? "extractive";

    try
    {
        var answer = string.Equals(answerMode, "ollama", StringComparison.OrdinalIgnoreCase)
            ? await ollamaGenerator.GenerateAsync(request.Message, request.History ?? [], sources, cancellationToken)
            : extractiveGenerator.Generate(sources);
        return Results.Ok(new ChatResponse(answer, sources));
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            "The configured Ollama service could not be reached. Start Ollama or switch Rag:GenerationMode to extractive.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
    {
        return Results.Problem(
            "Ollama did not finish generating an answer within five minutes. Try a shorter question or use extractive mode.",
            statusCode: StatusCodes.Status504GatewayTimeout);
    }
});

app.Run();

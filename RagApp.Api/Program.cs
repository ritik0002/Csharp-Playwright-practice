using RagApp.Api;

var builder = WebApplication.CreateBuilder(args);
var http = new HttpClient { BaseAddress = new Uri(builder.Configuration["Ollama:BaseUrl"]!) };
var ollama = new OllamaClient(http, builder.Configuration);

builder.Services.AddSingleton<IEmbeddingGenerator>(ollama);
builder.Services.AddSingleton<IAnswerGenerator>(ollama);
builder.Services.AddSingleton<RagService>();

var app = builder.Build();

app.MapPost("/api/documents", async (AddDocumentRequest request, RagService rag) =>
{
    await rag.AddDocumentAsync(request.Name, request.Content);
    return Results.Ok(new { message = "Document added." });
});

app.MapPost("/api/chat", async (AskRequest request, RagService rag) =>
    Results.Ok(await rag.AskAsync(request.Question)));

app.Run();

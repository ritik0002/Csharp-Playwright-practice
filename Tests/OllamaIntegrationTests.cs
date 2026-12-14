using Microsoft.Extensions.Configuration;
using RagApp.Api;

namespace TestProject1.Tests;

[TestFixture]
[Explicit("Run only when Ollama and its two models are installed locally.")]
public sealed class OllamaIntegrationTests
{
    [Test]
    public async Task LocalOllama_CanAnswerFromAnAddedDocument()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Ollama:ChatModel"] = "llama3.2",
                ["Ollama:EmbeddingModel"] = "nomic-embed-text"
            })
            .Build();
        using var http = new HttpClient { BaseAddress = new Uri("http://localhost:11434/") };
        var ollama = new OllamaClient(http, configuration);
        var rag = new RagService(ollama, ollama);
        await rag.AddDocumentAsync("guide.txt", "The product costs exactly $20.");

        var result = await rag.AskAsync("What does the product cost?");

        Assert.That(result.Sources[0].DocumentName, Is.EqualTo("guide.txt"));
        Assert.That(result.Answer, Does.Contain("20"));
    }
}

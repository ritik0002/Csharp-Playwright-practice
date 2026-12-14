using RagApp.Api;

namespace TestProject1.Tests;

[TestFixture]
public sealed class RagServiceTests
{
    [Test]
    public async Task AskAsync_WithMatchingDocument_ReturnsAnswerAndSource()
    {
        var answers = new FakeAnswerGenerator("It costs $20.");
        var rag = new RagService(new FakeEmbeddingGenerator(), answers);
        await rag.AddDocumentAsync("guide.txt", "The product costs $20.");

        var result = await rag.AskAsync("What does the product cost?");

        Assert.That(result.Answer, Is.EqualTo("It costs $20."));
        Assert.That(result.Sources[0].DocumentName, Is.EqualTo("guide.txt"));
        Assert.That(answers.LastPrompt, Does.Contain("The product costs $20."));
    }

    [Test]
    public async Task AskAsync_WithoutMatchingDocument_SaysItDoesNotKnow()
    {
        var answers = new FakeAnswerGenerator("Should not be called.");
        var rag = new RagService(new FakeEmbeddingGenerator(), answers);

        var result = await rag.AskAsync("What does the product cost?");

        Assert.That(result.Answer, Is.EqualTo("I don't know based on the documents."));
        Assert.That(result.Sources, Is.Empty);
        Assert.That(answers.CallCount, Is.Zero);
    }

    private sealed class FakeEmbeddingGenerator : IEmbeddingGenerator
    {
        public Task<float[]> EmbedAsync(string text)
        {
            var vector = text.Contains("product", StringComparison.OrdinalIgnoreCase)
                ? new[] { 1f, 0f }
                : new[] { 0f, 1f };
            return Task.FromResult(vector);
        }
    }

    private sealed class FakeAnswerGenerator(string answer) : IAnswerGenerator
    {
        public string? LastPrompt { get; private set; }
        public int CallCount { get; private set; }

        public Task<string> GenerateAsync(string prompt)
        {
            LastPrompt = prompt;
            CallCount++;
            return Task.FromResult(answer);
        }
    }
}

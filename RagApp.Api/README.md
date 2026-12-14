# Local RAG learning project

This starter is intentionally local-only. It does not call Azure, create cloud resources, or need an Azure subscription. The automated tests use fake models, so running the tests does not need Ollama or make model requests.

## What the app demonstrates

A RAG request follows these simple steps:

1. `POST /api/documents` sends one piece of text to the API.
2. Ollama turns the text into a list of numbers (an embedding). The app keeps the text and numbers in memory.
3. `POST /api/chat` turns the question into an embedding too.
4. The app compares the two embeddings, picks the closest text, and gives that text plus the question to Ollama.
5. The API returns Ollama's answer and the source text.

This first example keeps each document as one piece of text, without chunking. The in-memory list disappears when the API restarts. That keeps the RAG steps visible; real document chunking and persistent search storage can be added later.

## Run the deterministic tests (no Ollama required)

From the repository root:

```powershell
dotnet test .\TestProject1.csproj --filter FullyQualifiedName~RagServiceTests
```

The tests replace embeddings and answer generation with small fakes. This makes the tests predictable and free of model calls. They check that relevant text reaches the prompt with a citation and that the app declines to answer when there are no relevant sources.

There is also an opt-in test that uses your real local Ollama models. It is marked explicit so normal test runs never unexpectedly start model inference:

```powershell
dotnet test .\TestProject1.csproj --filter FullyQualifiedName~OllamaIntegrationTests
```

Run it only after starting Ollama and downloading both models below. This test makes local model calls, but does not call Azure or another hosted model provider.

## Run the app locally with Ollama

Ollama itself runs locally. Its model downloads use disk space and internet bandwidth; local inference also uses your computer's resources.

Pull the models once:

```powershell
ollama pull llama3.2
ollama pull nomic-embed-text
```

Start Ollama, then run the API:

```powershell
dotnet run --project .\RagApp.Api\RagApp.Api.csproj
```

The default Ollama address and model names are in `appsettings.json`. Override them with environment variables if needed; for example, `Ollama__BaseUrl` maps to `Ollama:BaseUrl`.

## Try the API

Use the API address printed by `dotnet run` (the default HTTP address is usually `http://localhost:5000`):

```powershell
$document = @{ name = 'product-guide.txt'; content = 'The product costs $20 and includes a one-year warranty.' } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri 'http://localhost:5000/api/documents' -ContentType 'application/json' -Body $document

$question = @{ question = 'What does the product cost?' } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri 'http://localhost:5000/api/chat' -ContentType 'application/json' -Body $question
```

## How the tests work

The existing NUnit test project calls the RAG service directly. Its unit tests use fake models; the optional Ollama test uses your real local models.

- `RagServiceTests` are unit tests. They pass fake embedding and answer-generator implementations into `RagService`, so each test controls its inputs and checks a specific behavior. These run quickly and do not need Ollama.
- `OllamaIntegrationTests` use your actual local models and are marked Explicit, so they only run when you choose to.

Playwright tests a website through a browser. This starter is API-only and has no chat page, so its RAG tests call the service directly. If we add a chat page later, Playwright can test typing a question and seeing an answer and source.

For each test, use **Arrange → Act → Assert**: add a document, ask a question, then check the answer and source. No Azure resource or credential is used; Ollama inference runs locally.

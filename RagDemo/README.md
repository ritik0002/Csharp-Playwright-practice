# RAG Help Desk demo

A small local document-answering chatbot with a seeded knowledge base, text/Markdown uploads, keyword retrieval, source citations, conversation history, and an optional Ollama-backed answer generator.

## Run the app

From the repository root:

```powershell
dotnet run --project .\RagDemo\RagDemo.csproj --urls http://localhost:5080
```

Open <http://localhost:5080>. The default `extractive` mode needs no API key or model and deterministically returns matching document excerpts. It demonstrates retrieval and grounding, not free-form LLM generation.

To use the configured local Ollama model (Qwen 3.5 2B, about 2.7 GB), pull it once, then run:

```powershell
ollama pull qwen3.5:2b
$env:Rag__GenerationMode = 'ollama'
dotnet run --project .\RagDemo\RagDemo.csproj --urls http://localhost:5080
```

If `ollama` is not recognized in PowerShell, use its full path for the pull command:

```powershell
& "$env:LOCALAPPDATA\Programs\Ollama\ollama.exe" pull qwen3.5:2b
```

Ollama must be running at `http://localhost:11434`. Override `Rag__OllamaUrl` or `Rag__OllamaModel` to use another local endpoint or model. The answer prompt requires the model to stay within retrieved excerpts; source citations are returned separately by the API.

## Exercise the RAG workflow

- Ask about the seeded return policy or shipping guide. The response includes source citations.
- Ask something absent from the documents; the deterministic mode explicitly says it could not find the answer.
- Upload a `.txt` or `.md` file (maximum 100 KB), then ask about its contents. Documents are held in memory and reset when the app restarts.
- `GET /api/health`, `GET /api/documents`, `POST /api/documents`, and `POST /api/chat` are available for API checks.



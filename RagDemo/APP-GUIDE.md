# RAG Help Desk — Application Guide

This guide explains the small document-question-answering application in this folder: what it does, how a question flows through it, how to run it, and which parts use a language model.

> **At a glance:** The web app runs locally. Its default answer mode is deterministic and does not call an AI service. Ollama support is optional and must be installed and configured separately.

## What the app does

- Starts with sample return-policy and shipping documents.
- Lets you upload `.txt` and `.md` files up to 100 KB.
- Splits documents into paragraph-sized chunks and retrieves up to three relevant chunks using simple keyword overlap.
- Answers with retrieved excerpts and shows the source filenames.
- Says it could not find the answer when no relevant chunk is retrieved in the default mode.
- Can optionally send the retrieved excerpts and recent chat history to a local Ollama model to generate a conversational answer.

Uploaded documents and chat history are held in memory: uploads disappear when the server restarts. This is a learning/demo app, not a production document store.

## Picture: how a question is answered

![RAG Help Desk request flow](./rag-flow.svg)

1. A user asks a question in the browser.
2. The API combines the current question with a few recent user turns for retrieval.
3. The knowledge base scores document chunks by shared keywords and returns up to three matches.
4. In **extractive** mode, the app returns those matching excerpts directly. In **ollama** mode, the excerpts and recent conversation are sent to the configured local model.
5. The browser displays the answer and source filenames.

## Run it

From the repository root in PowerShell:

```powershell
dotnet run --project .\RagDemo\RagDemo.csproj --urls http://localhost:5080
```

Open [http://localhost:5080](http://localhost:5080). Try asking `How many days do I have to return an item?` or upload a small `.txt`/`.md` file and ask about its contents.

### Default mode: no model required

`RagDemo/appsettings.json` sets `Rag:GenerationMode` to `extractive`. This returns retrieved text as-is and does not need Ollama, an API key, or a paid AI endpoint. The retrieval is basic keyword matching—not vector search or embeddings—so it may miss paraphrases or return a weak match.

### Optional local Ollama mode

To use a model on your computer, install Ollama separately and download the configured Qwen 3.5 2B model (about 2.7 GB) once:

```powershell
ollama pull qwen3.5:2b
```

If `ollama` is not recognized in PowerShell, use its full path:

```powershell
& "$env:LOCALAPPDATA\Programs\Ollama\ollama.exe" pull qwen3.5:2b
```

Make sure Ollama is running, then start the app with:

```powershell
$env:Rag__GenerationMode = 'ollama'
dotnet run --project .\RagDemo\RagDemo.csproj --urls http://localhost:5080
```

The app calls Ollama at `http://localhost:11434` by default. Change `Rag:OllamaUrl` or `Rag:OllamaModel` in `appsettings.json` if needed. If Ollama is unavailable while this mode is selected, the API reports a service-unavailable error; it does not silently switch modes.

**Cost note:** Local extractive mode has no model usage charges. Local Ollama normally has no per-request API charge either; downloading a model uses internet data and disk space, and inference uses your computer's resources. A hosted model/API would have its own pricing.

## API overview

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` | `/api/health` | Reports whether the app is running. |
| `GET` | `/api/documents` | Lists documents currently in memory. |
| `POST` | `/api/documents` | Uploads a UTF-8 `.txt` or `.md` document (up to 100 KB). |
| `POST` | `/api/chat` | Retrieves document excerpts and returns an answer with source citations. |

Example chat request:

```json
{
  "message": "How long do returns take?",
  "history": []
}
```

The response contains an `answer` and a `sources` array. The UI itself is served from `RagDemo/wwwroot/index.html`.

## Main pieces of the implementation

- `Program.cs` — configures the web app and HTTP endpoints, validates document uploads, and selects the answer mode.
- `KnowledgeBase.cs` — holds the sample and uploaded documents, creates paragraph chunks, performs keyword retrieval, and provides deterministic extractive answers.
- `OllamaAnswerGenerator.cs` — sends a grounded prompt to Ollama's local `/api/generate` endpoint when Ollama mode is selected.
- `RagModels.cs` — request/response data contracts, chat turns, and source citations.
- `wwwroot/index.html` — the chat page, document upload form, and browser-side API calls.
- `appsettings.json` — answer mode and Ollama URL/model defaults.

## Scope and limitations

This is intentionally small. It accepts plain text and Markdown only, keeps documents in memory, uses simple keyword retrieval, and has no authentication, persistent storage, embedding model, vector database, or document parsing for PDF/Word files. Ollama mode is optional and has not been installed or model-downloaded as part of this app setup.

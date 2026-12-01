# RagApi

RagApi is an ASP.NET Core 8 Retrieval-Augmented Generation (RAG) backend. It accepts PDF documents, extracts and chunks their text, creates embeddings with Ollama, stores document vectors in Qdrant, and generates answers grounded in the most relevant uploaded content.

## Features

- PDF upload and text extraction
- Fixed-size text chunking
- Ollama embeddings with `nomic-embed-text`
- Vector storage and semantic search with Qdrant
- Context-grounded responses with Ollama `phi3`
- SQLite support through Entity Framework Core
- Swagger/OpenAPI for development

## Architecture

```text
PDF upload
    |
    v
PdfService -> ChunkService -> EmbeddingService (Ollama)
                                      |
                                      v
                               Qdrant vector collection
                                      ^
                                      |
Question -> EmbeddingService --------+
                                      |
                                      v
                          Top 5 relevant chunks
                                      |
                                      v
                         LlmService -> phi3 answer
```

## Technology Stack

| Component | Technology |
| --- | --- |
| API | ASP.NET Core 8, C# |
| PDF processing | iText 8 |
| Database | SQLite, Entity Framework Core 8 |
| Embeddings | Ollama `nomic-embed-text` |
| Answer generation | Ollama `phi3` |
| Vector database | Qdrant |
| API documentation | Swagger / Swashbuckle |

## Project Structure

```text
Controllers/       HTTP endpoints
Services/          PDF, chunking, embedding, chat, and Qdrant logic
Models/            Request-independent models and upload results
Data/              Entity Framework Core database context
Migrations/        EF Core SQLite migrations
Helper/            Supporting helpers
Properties/        Development launch profiles
```

## Prerequisites

- .NET 8 SDK
- Ollama
- Docker
- PowerShell or a similar terminal

The backend expects:

- Ollama API: `http://localhost:11434`
- Qdrant gRPC: `localhost:6334`
- HTTP API: `http://localhost:5031`

## Setup

### 1. Start Qdrant

```powershell
docker run --name rag-qdrant `
  -p 6333:6333 `
  -p 6334:6334 `
  -d qdrant/qdrant
```

The API automatically creates `rag_collection` if it does not exist:

- Vector size: `768`
- Distance metric: cosine

### 2. Install the Ollama models

```powershell
ollama pull nomic-embed-text
ollama pull phi3
ollama serve
```

### 3. Configure the application

Default configuration is in `appsettings.json`:

```json
{
  "Qdrant": {
    "Host": "localhost",
    "GrpcPort": 6334
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=rag.db"
  }
}
```

Configuration overrides can be supplied through environment variables, for example:

```powershell
$env:Qdrant__Host = "localhost"
$env:Qdrant__GrpcPort = "6334"
$env:ConnectionStrings__DefaultConnection = "Data Source=rag.db"
```

### 4. Apply migrations

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update
```

### 5. Run the API

```powershell
dotnet restore
dotnet build
dotnet run
```

Open Swagger in development:

```text
http://localhost:5031/swagger
```

## API

### Upload a PDF

```http
POST /api/upload
Content-Type: multipart/form-data
```

PowerShell example:

```powershell
$form = @{
    file = Get-Item "C:\path\to\document.pdf"
}

Invoke-RestMethod `
    -Uri "http://localhost:5031/api/upload" `
    -Method Post `
    -Form $form
```

The upload flow:

1. Extract text from the PDF.
2. Split text into chunks of up to 500 characters.
3. Generate one 768-dimensional embedding per chunk.
4. Insert each chunk and embedding into Qdrant.

### Ask a question

```http
POST /api/chat
Content-Type: application/json
```

PowerShell example:

```powershell
Invoke-RestMethod `
    -Uri "http://localhost:5031/api/chat" `
    -Method Post `
    -ContentType "application/json" `
    -Body '"Summarize the uploaded document."'
```

The API embeds the question, retrieves the five closest chunks from Qdrant, and asks `phi3` to answer using only that retrieved context.

Example successful response:

```text
"The retrieved document context summarized in plain text."
```

### Test Qdrant

```http
GET /api/upload/test-qdrant
```

PowerShell example:

```powershell
Invoke-RestMethod -Uri "http://localhost:5031/api/upload/test-qdrant"
```

## How RAG Works

1. `PdfService` extracts text from each uploaded PDF page.
2. `ChunkService` divides the extracted text into 500-character chunks.
3. `EmbeddingService` converts each chunk into a vector with Ollama.
4. `QdrantService` stores each vector and its source text.
5. `ChatService` converts a user question into a vector.
6. Qdrant finds the five most relevant text chunks.
7. `LlmService` sends the question and retrieved context to `phi3`.

## Development Notes

- Swagger is enabled only in the development environment.
- `rag.db` stores EF Core application data; uploaded vectors are stored in Qdrant.
- A PDF must contain extractable text. Scanned-image-only PDFs require OCR.
- Ollama and Qdrant must be running for upload embeddings and chat responses.
- If a service is unavailable, the embedding or LLM call may return an empty/error result rather than a generated answer.

# RagApi

RagApi is an ASP.NET Core 8 Retrieval-Augmented Generation (RAG) API. It extracts text from PDF files, creates text chunks and embeddings, stores the vectors in Qdrant, and uses an Ollama model to answer questions using relevant document context.

## Features

- PDF text extraction
- Fixed-size text chunking
- Vector embeddings with Ollama `nomic-embed-text`
- Vector storage and similarity search with Qdrant
- Context-grounded answers with Ollama `phi3`
- SQLite database support through Entity Framework Core
- Swagger/OpenAPI documentation in the development environment

## Technology Stack

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8 with SQLite
- iText 8 for PDF text extraction
- Qdrant .NET Client
- Ollama for embeddings and text generation
- Swashbuckle for Swagger

## Project Structure

```text
Controllers/       HTTP API endpoints
Services/          PDF, chunking, embedding, Qdrant, and LLM services
Models/            API and database models
Data/              Entity Framework database context
Migrations/        SQLite database migrations
Helper/            Supporting helper classes
Properties/        ASP.NET launch profiles
```

## Prerequisites

Install the following locally:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Ollama](https://ollama.com/)
- [Docker](https://www.docker.com/) (for running Qdrant)

The API expects Ollama at `http://localhost:11434` and Qdrant at `localhost:6334`.

## Setup

### 1. Start Qdrant

Run Qdrant in Docker:

```powershell
docker run --name rag-qdrant -p 6333:6333 -p 6334:6334 -d qdrant/qdrant
```

The API automatically creates a collection named `rag_collection` with:

- Vector size: `768`
- Distance: cosine

Stop and restart the container with:

```powershell
docker stop rag-qdrant
docker start rag-qdrant
```

### 2. Install Ollama Models

```powershell
ollama pull nomic-embed-text
ollama pull phi3
```

Start Ollama before running the API if it is not already running.

### 3. Configure the Application

The default settings are in `appsettings.json`:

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

The application also accepts `Qdrant__Host`, `Qdrant__GrpcPort`, and `ConnectionStrings__DefaultConnection` as environment variables.

### 4. Apply Database Migrations

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update
```

The SQLite database is named `rag.db`.

### 5. Restore, Build, and Run

```powershell
dotnet restore
dotnet build
dotnet run
```

The HTTP launch profile uses `http://localhost:5031`. The Swagger UI is available in development at:

```text
http://localhost:5031/swagger
```

## API Endpoints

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

Successful response:

```json
{
  "message": "Uploaded successfully",
  "chunkCount": 12
}
```

The PDF is converted into chunks of up to 500 characters. Upload processing sends each chunk to the embedding model and stores it in Qdrant.

### Ask a Question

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

The API creates a query embedding, finds the five most relevant chunks in Qdrant, and sends those chunks with the question to `phi3`.

### Test Qdrant

```http
GET /api/upload/test-qdrant
```

PowerShell example:

```powershell
Invoke-RestMethod -Uri "http://localhost:5031/api/upload/test-qdrant"
```

This endpoint verifies that the Qdrant collection is available and returns collection information.

## How It Works

1. A PDF is uploaded to `/api/upload`.
2. `PdfService` extracts text from the PDF.
3. `ChunkService` divides the text into chunks of 500 characters.
4. `EmbeddingService` sends each chunk to Ollama and receives a 768-dimensional embedding.
5. `QdrantService` inserts each chunk and its embedding into `rag_collection`.
6. `/api/chat` embeds the user's question.
7. Qdrant returns the five most relevant text chunks.
8. `LlmService` sends the question and retrieved context to the `phi3` model.

## Development Notes

- Swagger is enabled only in the development environment.
- Upload processing currently clears the SQLite chunk table before processing a new PDF, while Qdrant stores new points by generated UUID.
- Ollama and Qdrant must be available at startup for full RAG functionality.
- PDF uploads must contain extractable text; scanned-image-only PDFs are not supported unless OCR is added.

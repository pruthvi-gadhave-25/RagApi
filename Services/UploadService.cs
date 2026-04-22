using Microsoft.AspNetCore.Http;
using Qdrant.Client.Grpc;
using RagApi.Data;
using RagApi.Models;
using System.Text.Json;

namespace RagApi.Services;

public class UploadService
{
    private readonly PdfService _pdf;
    private readonly ChunkService _chunk;
    private readonly AppDbContext _db;
    private readonly EmbeddingService _embed;
    private readonly QdrantService _qdrantService;


    public UploadService(PdfService pdf, ChunkService chunk, AppDbContext db, EmbeddingService embeddingService,
        QdrantService qdrantService
        )
    {
        _pdf = pdf;
        _chunk = chunk;
        _db = db;
        _embed = embeddingService;
        _qdrantService = qdrantService;
    }

    public async Task<UploadResult> ProcessUploadAsync(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return new UploadResult { Success = false, Message = "No file provided", ChunkCount = 0 };
            }

            // read stream and extract text
            using var stream = file.OpenReadStream();
            var text = _pdf.ExtractTextFromPdf(stream);

            if (string.IsNullOrWhiteSpace(text))
            {
                return new UploadResult { Success = false, Message = "Could not extract text from file", ChunkCount = 0 };
            }

            var chunks = _chunk.ChunkText(text);

            _db.Chunks.RemoveRange(_db.Chunks);
            await _db.SaveChangesAsync();

            int count = 0;
            foreach (var c in chunks)
            {
                //var embedding = await _embed.GetEmbedding(c);
                var vector = await _embed.GetEmbedding(c);
                
                await _qdrantService.InsertAsync(
                    id: Guid.NewGuid().ToString(),
                    vector: vector,
                    text: c
                );

                count++;
            }

            Console.WriteLine(count);
            return new UploadResult { Success = true, Message = "Uploaded successfully", ChunkCount = count };
        }
        catch (Exception ex)
        {
            return new UploadResult { Success = false, Message = ex.Message, ChunkCount = 0 };
        }
    }
}

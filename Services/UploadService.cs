using Microsoft.AspNetCore.Http;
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

    public UploadService(PdfService pdf, ChunkService chunk, AppDbContext db, EmbeddingService embeddingService)
    {
        _pdf = pdf;
        _chunk = chunk;
        _db = db;
        _embed = embeddingService;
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
            foreach (var c in chunks)
            {
                var embedding = await _embed.GetEmbedding(c);

                _db.Chunks.Add(new Chunk
                {
                    Content = c,
                    EmbeddingJson = JsonSerializer.Serialize(embedding)
                });
            }

            await _db.SaveChangesAsync();

            return new UploadResult { Success = true, Message = "Uploaded successfully", ChunkCount = chunks.Count };
        }
        catch (Exception ex)
        {
            return new UploadResult { Success = false, Message = ex.Message, ChunkCount = 0 };
        }
    }
}

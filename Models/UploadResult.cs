namespace RagApi.Models;

public class UploadResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int ChunkCount { get; set; }
}

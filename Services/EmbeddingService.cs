using System.Text;
using System.Text.Json;

namespace RagApi.Services
{
    public class EmbeddingService
    {
        private readonly HttpClient _http;

        public EmbeddingService(HttpClient http)
        {
            _http = http;
        }

        public async Task<float[]> GetEmbedding(string text)
        {
            try
            {
                var body = new
                {
                    model = "nomic-embed-text",
                    prompt = text
                };

                var res = await _http.PostAsync("http://localhost:11434/api/embeddings",
                    new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
                );

                if (!res.IsSuccessStatusCode)
                {
                    return Array.Empty<float>();
                }

                var json = await res.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("embedding", out var embeddingElement))
                {
                    return Array.Empty<float>();
                }

                return embeddingElement.EnumerateArray().Select(x => x.GetSingle()).ToArray();
            }
            catch
            {                
                return Array.Empty<float>();
            }
        }
    }

}

using RagApi.Data;
using RagApi.Helper;
using System.Text.Json;

namespace RagApi.Services
{
    public class ChatService
    {

        private readonly AppDbContext _db;
        private readonly EmbeddingService _embed;
        private readonly LlmService _llmService;

        public ChatService(AppDbContext db, EmbeddingService embed, LlmService llmService)
        {
            _db = db;
            _embed = embed;
            _llmService = llmService;
        }

        public async Task<string> Ask(string question)
        {
            // 1. Convert question → embedding
            var questionEmbedding = await _embed.GetEmbedding(question);

            // 2. Get all chunks
            var chunks = _db.Chunks.ToList();

            // 3. Compare similarity
            var scored = chunks.Select(c =>
            {
                var emb = JsonSerializer.Deserialize<float[]>(c.EmbeddingJson);

                var score = SimilarityHelper.CosineSimilarity(questionEmbedding, emb);

                return new { c.Content, Score = score };
            });

            // 4. Take top 3
            var topChunks = scored.OrderByDescending(x => x.Score).Take(3).Select(x => x.Content);

            // 5. Combine context
            var context = string.Join("\n", topChunks);

            var prompt = $@"
                    Use the context below to answer the question.

                    Context:
                    {context}

                    Question:
                    {question}

                    Answer in simple and clear words:
                    ";

            var answer = await _llmService.Generate(prompt);

            return answer;
        }

    }

}

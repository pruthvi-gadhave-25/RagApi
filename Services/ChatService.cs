using Qdrant.Client.Grpc;
using RagApi.Data;
using RagApi.Helper;
using RagApi.Services.Interface;
using System.Text.Json;

namespace RagApi.Services
{
    public class ChatService
    {

        private readonly AppDbContext _db;
        private readonly EmbeddingService _embed;
        private readonly LlmService _llmService;
        private readonly IQdrantService _qdrantService;

        public ChatService(AppDbContext db, EmbeddingService embed, LlmService llmService , IQdrantService qdrantService)
        {
            _db = db;
            _embed = embed;
            _llmService = llmService;
            _qdrantService = qdrantService;
        }

        public async Task<string> Ask(string question)
        {
            // 1. Convert question → vector
            var queryVector = await _embed.GetEmbedding(question);

            // 2. Search Qdrant
            var results = await _qdrantService.SearchAsync(queryVector, topK: 5);

            if (results == null || results.Count == 0)
                return "No relevant information found.";

            // 3. Extract context
            var context = string.Join("\n\n",
                results.Select(r => r.Payload["text"].ToString()));

            // 4. Build prompt
            var prompt = $@"
                    Answer the question using ONLY the context below.

                    Context:
                    {context}

                    Question:
                    {question}
                    ";

            // 5. Send to LLM
            var answer = await _llmService.Generate(prompt);

            return answer;
        }

    }

}

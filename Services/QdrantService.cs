using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using RagApi.Services.Interface;
using System.Collections;

namespace RagApi.Services
{
    public class QdrantService : IQdrantService
    {
        private readonly QdrantClient _client;
        private readonly QdrantOptions _options;

        public QdrantService(IOptions<QdrantOptions> options)
        {
            _options = options.Value;
            _client = new QdrantClient(_options.Host, _options.GrpcPort);
        }

        public async Task EnsureCollectionAsync()
        {
            var exists = await _client.CollectionExistsAsync(_options.CollectionName);

            if (!exists)
            {
                await _client.CreateCollectionAsync(
                    _options.CollectionName,
                    new VectorParams
                    {
                        Size = (ulong)_options.VectorSize,
                        Distance = Distance.Cosine
                    });
            }
        }

        public async Task InsertAsync(string id, float[] vector, string text)
        {
            await EnsureCollectionAsync();

            var point = new PointStruct
            {
                Id = new PointId { Uuid = id },
                Vectors = vector,
                Payload = { { "text", text }}
            };

            await _client.UpsertAsync(_options.CollectionName, new[] { point });
        }

        public async Task<IReadOnlyList<ScoredPoint>> SearchAsync(float[] vector, int topK = 5)
        {
            await EnsureCollectionAsync();

            return await _client.SearchAsync(
                _options.CollectionName,
                vector,
                limit: (ulong)topK
            );
        }

        //public async Task DeleteAsync(string id)
        //{
        //    await EnsureCollectionAsync();

        //    var selector = new PointsSelector();
        //    selector.Points.Add(new PointId { Uuid = id });

        //    await _client.DeleteAsync(_options.CollectionName, selector);
        //}
        public async Task<CollectionInfo?> GetCollectionInfoAsync()
        {
            await EnsureCollectionAsync();
            return await _client.GetCollectionInfoAsync(_options.CollectionName);
        }

    }


    public class QdrantOptions
    {
        public string Host { get; set; } = "localhost";
        public int GrpcPort { get; set; } = 6334;
        public string CollectionName { get; set; } = "rag_collection";
        public int VectorSize { get; set; } = 768;
    }
}


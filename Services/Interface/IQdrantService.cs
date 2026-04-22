using Qdrant.Client.Grpc;

namespace RagApi.Services.Interface
{
    public interface IQdrantService
    {
        Task EnsureCollectionAsync();
        Task InsertAsync(string id, float[] vector, string text);
        Task<IReadOnlyList<ScoredPoint>> SearchAsync(float[] vector, int topK = 5);
        //Task DeleteAsync(string id);
        Task<CollectionInfo?> GetCollectionInfoAsync();
    }
}

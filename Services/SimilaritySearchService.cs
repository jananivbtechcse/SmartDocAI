using SmartDocAI.Models;

namespace SmartDocAI.Services
{
    public class SimilaritySearchService
    {
        private readonly VectorStoreService _vectorStore;

        public SimilaritySearchService(VectorStoreService vectorStore)
        {
            _vectorStore = vectorStore;
        }

        public List<DocumentChunk> Search(
            List<float> questionEmbedding,
            int topK = 3)
        {
            return _vectorStore.GetAllChunks()
                .Select(chunk => new
                {
                    Chunk = chunk,
                    Score = CosineSimilarity(
                        questionEmbedding,
                        chunk.Embedding)
                })
                .OrderByDescending(result => result.Score)
                .Take(topK)
                .Select(result => result.Chunk)
                .ToList();
        }

        private static double CosineSimilarity(
            List<float> a,
            List<float> b)
        {
            if (a.Count == 0 || a.Count != b.Count)
                return 0;

            double dotProduct = 0;
            double magnitudeA = 0;
            double magnitudeB = 0;

            for (int i = 0; i < a.Count; i++)
            {
                dotProduct += a[i] * b[i];
                magnitudeA += a[i] * a[i];
                magnitudeB += b[i] * b[i];
            }

            if (magnitudeA == 0 || magnitudeB == 0)
                return 0;

            return dotProduct /
                (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
        }
    }
}
using SmartDocAI.Models;

namespace SmartDocAI.Services
{
    public class VectorStoreService
    {
        private readonly List<DocumentChunk> _chunks = new();
        private readonly object _lock = new();

        public void ReplaceChunks(List<DocumentChunk> chunks)
        {
            lock (_lock)
            {
                _chunks.Clear();
                _chunks.AddRange(chunks);
            }
        }

        public List<DocumentChunk> GetAllChunks()
        {
            lock (_lock)
            {
                return _chunks.ToList();
            }
        }

        public int GetChunkCount()
        {
            lock (_lock)
            {
                return _chunks.Count;
            }
        }
    }
}
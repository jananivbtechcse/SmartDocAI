namespace SmartDocAI.Models
{
    public class DocumentChunk
    {
        public string Text { get; set; } = string.Empty;

        public List<float> Embedding { get; set; } = new();
    }
}
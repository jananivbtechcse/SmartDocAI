namespace SmartDocAI.Services
{
    public class TextChunkService
    {
        public List<string> SplitText(
            string text,
            int chunkSize = 1000,
            int overlap = 200)
        {
            var chunks = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
            {
                return chunks;
            }

            if (chunkSize <= 0 || overlap < 0 || overlap >= chunkSize)
            {
                throw new ArgumentException(
                    "Invalid chunk size or overlap value.");
            }

            int step = chunkSize - overlap;

            for (int i = 0; i < text.Length; i += step)
            {
                int length = Math.Min(
                    chunkSize,
                    text.Length - i);

                string chunk = text.Substring(i, length);

                chunks.Add(chunk);

                if (i + length >= text.Length)
                {
                    break;
                }
            }

            return chunks;
        }
    }
}
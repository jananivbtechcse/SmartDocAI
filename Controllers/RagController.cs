using Microsoft.AspNetCore.Mvc;
using SmartDocAI.Models;
using SmartDocAI.Services;

namespace SmartDocAI.Controllers
{
    [ApiController]
    [Route("api/rag")]
    public class RagController : ControllerBase
    {
        private readonly PdfService _pdfService;
        private readonly TextChunkService _textChunkService;
        private readonly EmbeddingService _embeddingService;
        private readonly VectorStoreService _vectorStore;
        private readonly SimilaritySearchService _searchService;
        private readonly GeminiService _geminiService;

        public RagController(
            PdfService pdfService,
            TextChunkService textChunkService,
            EmbeddingService embeddingService,
            VectorStoreService vectorStore,
            SimilaritySearchService searchService,
            GeminiService geminiService)
        {
            _pdfService = pdfService;
            _textChunkService = textChunkService;
            _embeddingService = embeddingService;
            _vectorStore = vectorStore;
            _searchService = searchService;
            _geminiService = geminiService;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPdf(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please upload a PDF.");

            if (!string.Equals(
                Path.GetExtension(file.FileName),
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only PDF files are allowed.");

            try
            {
                using var stream = file.OpenReadStream();

                string extractedText =
                    _pdfService.ExtractText(stream);

                if (string.IsNullOrWhiteSpace(extractedText))
                    return BadRequest("No readable text found.");

                var chunks =
                    _textChunkService.SplitText(extractedText);

                var documents = new List<DocumentChunk>();

                foreach (var chunk in chunks)
                {
                    var embedding =
                        await _embeddingService
                            .GenerateEmbeddingAsync(
                                chunk,
                                "RETRIEVAL_DOCUMENT");

                    documents.Add(new DocumentChunk
                    {
                        Text = chunk,
                        Embedding = embedding
                    });
                }

                _vectorStore.ReplaceChunks(documents);

                return Ok(new
                {
                    Message = "PDF processed successfully!",
                    FileName = file.FileName,
                    TotalChunks = chunks.Count,
                    StoredChunks = _vectorStore.GetChunkCount()
                });
            }
            catch (HttpRequestException ex)
{
    return StatusCode(503, new
    {
        Message = "Gemini API request failed.",
        ProviderStatus = ex.StatusCode?.ToString() ?? "Unknown"
    });
}
            catch (InvalidOperationException ex)
            {
                return StatusCode(500, new
                {
                    Message = ex.Message
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Message = "PDF processing failed."
                });
            }
        }

        [HttpPost("ask")]
        public async Task<IActionResult> AskQuestion(
            [FromBody] AskQuestionRequest request)
        {
            if (_vectorStore.GetChunkCount() == 0)
                return BadRequest(
                    "Upload a PDF before asking questions.");

            if (string.IsNullOrWhiteSpace(request.Question))
                return BadRequest("Please enter a question.");

            try
            {
                var questionEmbedding =
                    await _embeddingService.GenerateEmbeddingAsync(
                        request.Question,
                        "RETRIEVAL_QUERY");

                var relevantChunks =
                    _searchService.Search(questionEmbedding, 3);

                string context = string.Join(
                    "\n\n",
                    relevantChunks.Select(chunk => chunk.Text));

                string answer =
                    await _geminiService.GenerateAnswerAsync(
                        request.Question,
                        context);

                return Ok(new
                {
                    Question = request.Question,
                    Answer = answer,
                    RetrievedChunks = relevantChunks.Count
                });
            }
catch (HttpRequestException ex)
{
    return StatusCode(503, new
    {
        Message = "Gemini answer generation failed.",
        ProviderStatus = ex.StatusCode?.ToString() ?? "Unknown",
        ProviderHttpCode = (int?)ex.StatusCode
    });
}
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Message = "Unable to answer the question."
                });
            }
        }
    }
}
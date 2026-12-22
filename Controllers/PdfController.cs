using Microsoft.AspNetCore.Mvc;

namespace SmartDocAI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PdfController : ControllerBase
    {
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public IActionResult UploadPdf(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Please select a PDF file.");
            }

            if (!string.Equals(
                Path.GetExtension(file.FileName),
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only PDF files are allowed.");
            }

            return Ok(new
            {
                Message = "PDF uploaded successfully!",
                FileName = file.FileName,
                FileSize = file.Length
            });
        }
    }
}

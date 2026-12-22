using System.ComponentModel.DataAnnotations;

namespace SmartDocAI.Models
{
    public class AskQuestionRequest
    {
        [Required]
        [MinLength(1)]
        public string Question { get; set; } = string.Empty;
    }
}
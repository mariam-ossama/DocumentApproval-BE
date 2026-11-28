using DocumentApproval.BLL.DTOs.Documents;
using System.ComponentModel.DataAnnotations;

namespace DocumentApproval.API.Models
{
    public class SubmitDocumentForm : SubmitDocumentRequest
    {
        [Required]
        public IFormFile File { get; set; } = null!;
    }
}

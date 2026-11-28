using DocumentApproval.BLL.DTOs.Documents;
using System.ComponentModel.DataAnnotations;

namespace DocumentApproval.API.Models
{
    public class ResubmitDocumentForm : ResubmitDocumentRequest
    {
        [Required]
        public IFormFile File { get; set; } = null!;
    }
}

using DocumentApproval.DAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DocumentApproval.BLL.DTOs.Documents
{
    public class SubmitDocumentRequest
    {
        [Required]
        [MaxLength(250)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(2000)]
        public string? Description { get; set; }
        [EnumDataType(typeof(Department))]
        public Department Department { get; set; }
        [EnumDataType(typeof(DocumentType))]
        public DocumentType Type { get; set; }
    }
}

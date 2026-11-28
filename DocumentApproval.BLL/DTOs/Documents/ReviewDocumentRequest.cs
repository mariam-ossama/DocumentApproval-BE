using DocumentApproval.DAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DocumentApproval.BLL.DTOs.Documents
{
    public sealed class ReviewDocumentRequest
    {
        [EnumDataType(typeof(DocumentStatus))]
        public DocumentStatus Decision { get; set; }
        [MaxLength(1000)]
        public string? Remarks { get; set; }
    }
}

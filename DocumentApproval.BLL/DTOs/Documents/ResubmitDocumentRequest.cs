using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DocumentApproval.BLL.DTOs.Documents
{
    public class ResubmitDocumentRequest
    {
        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}

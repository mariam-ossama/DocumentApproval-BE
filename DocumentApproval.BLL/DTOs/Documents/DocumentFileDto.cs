using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.DTOs.Documents
{
    public sealed class DocumentFileDto
    {
        public Stream Content { get; set; } = null!;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
    }
}

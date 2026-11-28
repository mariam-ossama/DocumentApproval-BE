using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.DTOs.Documents
{
    public sealed class DocumentUpload
    {
        public Stream Content { get; set; } = null!;
        public string FileName { get; set; } = string.Empty;
        public long Length { get; set; }
    }
}

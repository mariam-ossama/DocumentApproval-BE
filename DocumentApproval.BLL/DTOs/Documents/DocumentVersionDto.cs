using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.DTOs.Documents
{
    public sealed class DocumentVersionDto
    {
        public int Version { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileFormat { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; }
        public string UploadedBy { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}

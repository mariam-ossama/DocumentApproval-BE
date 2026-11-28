using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.DTOs.Documents
{
    public sealed class DocumentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string AuthorId { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileFormat { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public int Version { get; set; }
        public string? Feedback { get; set; }
        public string? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public IReadOnlyList<DocumentVersionDto> Versions { get; set; } = [];
        public IReadOnlyList<DocumentHistoryDto> History { get; set; } = [];
    }
}

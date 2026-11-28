using DocumentApproval.DAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.DAL.Data.Entities
{
    public class DocumentVersion
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid DocumentId { get; set; }
        public TechnicalDocument Document { get; set; } = null!;
        public int VersionNumber { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string StorageKey { get; set; } = string.Empty;
        public FileFormat FileFormat { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string UploadedById { get; set; } = string.Empty;
        public ApplicationUser UploadedBy { get; set; } = null!;
        public DateTime UploadedAt { get; set; }
        public string? Notes { get; set; }
    }
}

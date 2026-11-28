using DocumentApproval.DAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.DAL.Data.Entities
{
    public class TechnicalDocument
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Department Department { get; set; }
        public DocumentType Type { get; set; }
        public DocumentStatus Status { get; set; }= DocumentStatus.PendingApproval;
        public string AuthorId { get; set; } = string.Empty;
        public ApplicationUser Author { get; set; } = null!;
        public string? ReviewedById { get; set; }
        public ApplicationUser? ReviewedBy { get; set; }
        public string? Feedback { get; set; }
        public int CurrentVersion { get; set; } = 1;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public byte[] RowVersion { get; set; } = [];
        public ICollection<DocumentVersion> Versions { get; set; } = new List<DocumentVersion>();
        public ICollection<DocumentHistory> History { get; set; } = new List<DocumentHistory>();
    }
}

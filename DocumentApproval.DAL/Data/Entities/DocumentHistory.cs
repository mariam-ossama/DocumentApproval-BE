using DocumentApproval.DAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.DAL.Data.Entities
{
    public class DocumentHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid DocumentId { get; set; }
        public TechnicalDocument Document { get; set; } = null!;
        public DocumentAction Action { get; set; }
        public string PerformedById { get; set; } = string.Empty;
        public ApplicationUser PerformedBy { get; set; } = null!;
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

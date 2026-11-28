using DocumentApproval.DAL.Data.Entities;
using DocumentApproval.DAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.DAL.Repositories.Interfaces
{
    public interface IDocumentRepository
    {
        Task<IReadOnlyList<TechnicalDocument>> GetAllAsync(
            string? authorId,
            string? search,
            DocumentStatus? status,
            Department? department,
            CancellationToken cancellationToken = default);

        Task<TechnicalDocument?> GetByIdAsync(Guid id,CancellationToken cancellationToken = default);

        Task<TechnicalDocument?> GetForUpdateAsync(Guid id,CancellationToken cancellationToken = default);

        Task<Dictionary<DocumentStatus, int>> GetStatusCountsAsync(string? authorId,CancellationToken cancellationToken = default);

        Task AddAsync(TechnicalDocument document,CancellationToken cancellationToken = default);

        Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

using DocumentApproval.DAL.Data.DbContexts;
using DocumentApproval.DAL.Data.Entities;
using DocumentApproval.DAL.Data.Entities.Enums;
using DocumentApproval.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.DAL.Repositories.Classes
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly ApplicationDbContext _context;

        public DocumentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TechnicalDocument document, CancellationToken cancellationToken = default)
        {
            await _context.Documents.AddAsync(document,cancellationToken);
        }

        public async Task<IReadOnlyList<TechnicalDocument>> GetAllAsync(string? authorId, string? search, DocumentStatus? status, Department? department, CancellationToken cancellationToken = default)
        {
            var query = DocumentsQuery().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(authorId))
            {
                query = query.Where(x => x.AuthorId == authorId);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(x => x.Title.Contains(term));
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            if (department.HasValue)
            {
                query = query.Where(
                    x => x.Department == department.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<TechnicalDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await DocumentsQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task<TechnicalDocument?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await DocumentsQuery()
                .AsTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task<Dictionary<DocumentStatus, int>> GetStatusCountsAsync(string? authorId, CancellationToken cancellationToken = default)
        {
            var query = _context.Documents.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(authorId))
            {
                query = query.Where(x => x.AuthorId == authorId);
            }

            return await query
                .GroupBy(x => x.Status)
                .Select(group => new
                {
                    Status = group.Key,
                    Count = group.Count()
                })
                .ToDictionaryAsync(
                    x => x.Status,
                    x => x.Count,
                    cancellationToken);
        }

        public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                _context.ChangeTracker.Clear();

                return false;
            }

        }

        private IQueryable<TechnicalDocument> DocumentsQuery()
        {
            return _context.Documents
                .Include(x => x.Author)
                .Include(x => x.ReviewedBy)
                .Include(x => x.Versions)
                    .ThenInclude(x => x.UploadedBy)
                .Include(x => x.History)
                    .ThenInclude(x => x.PerformedBy)
                .AsSplitQuery();
        }
    }
}

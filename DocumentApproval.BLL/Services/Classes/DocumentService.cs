using DocumentApproval.BLL.Common.Errors;
using DocumentApproval.BLL.Common.Results;
using DocumentApproval.BLL.DTOs.Documents;
using DocumentApproval.BLL.Services.Helpers;
using DocumentApproval.BLL.Services.Interfaces;
using DocumentApproval.DAL.Data.Entities;
using DocumentApproval.DAL.Data.Entities.Enums;
using DocumentApproval.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Services.Classes
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _repository;
        private readonly IFileStorageService _fileStorage;

        public DocumentService(IDocumentRepository repository,
                               IFileStorageService fileStorage)
        {
            _repository = repository;
            _fileStorage = fileStorage;
        }
        public async Task<Result<IReadOnlyList<DocumentDto>>> GetAllAsync(string userId, string role, DocumentFilterRequest filter, CancellationToken cancellationToken = default)
        {
            if (!DocumentHelper.IsValidCaller(userId, role))
            {
                return Result<IReadOnlyList<DocumentDto>>.Failure(
                    DocumentErrors.AccessDenied);
            }

            if ((filter.Status.HasValue
                && !Enum.IsDefined(filter.Status.Value))
                || (filter.Department.HasValue
                && !Enum.IsDefined(filter.Department.Value)))
            {
                return Result<IReadOnlyList<DocumentDto>>.Failure(
                    DocumentErrors.InvalidInput);
            }

            var authorId = role == AppRoles.Manager
                ? null
                : userId;

            var documents = await _repository.GetAllAsync(
                authorId,
                filter.Search,
                filter.Status,
                filter.Department,
                cancellationToken);

            return Result<IReadOnlyList<DocumentDto>>.Success(
                documents.Select(DocumentHelper.MapDocument).ToList());
        }

        public async Task<Result<DocumentDto>> GetByIdAsync(Guid id, string userId, string role, CancellationToken cancellationToken = default)
        {
            var document = await _repository.GetByIdAsync(
                id,
                cancellationToken);

            if (document is null)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.NotFound);
            }

            if (!DocumentHelper.CanAccess(document, userId, role))
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.AccessDenied);
            }

            return Result<DocumentDto>.Success(
                DocumentHelper.MapDocument(document));
        }

        public async Task<Result<DocumentFileDto>> GetFileAsync(Guid id, int? version, string userId, string role, CancellationToken cancellationToken = default)
        {
            var document = await _repository.GetByIdAsync(
                id,
                cancellationToken);

            if (document is null)
            {
                return Result<DocumentFileDto>.Failure(
                    DocumentErrors.NotFound);
            }

            if (!DocumentHelper.CanAccess(document, userId, role))
            {
                return Result<DocumentFileDto>.Failure(
                    DocumentErrors.AccessDenied);
            }

            var requestedVersion = version
                ?? document.CurrentVersion;

            var file = document.Versions.FirstOrDefault(
                x => x.VersionNumber == requestedVersion);

            if (file is null)
            {
                return Result<DocumentFileDto>.Failure(
                    DocumentErrors.FileNotFound);
            }

            var stream = _fileStorage.OpenRead(file.StorageKey);

            if (stream is null)
            {
                return Result<DocumentFileDto>.Failure(
                    DocumentErrors.FileNotFound);
            }

            return Result<DocumentFileDto>.Success(
                new DocumentFileDto
                {
                    Content = stream,
                    FileName = file.FileName,
                    ContentType = file.ContentType
                });
        }

        public async Task<Result<IReadOnlyList<DocumentHistoryDto>>> GetHistoryAsync(Guid id, string userId, string role, CancellationToken cancellationToken = default)
        {
            var document = await _repository.GetByIdAsync(
                id,
                cancellationToken);

            if (document is null)
            {
                return Result<IReadOnlyList<DocumentHistoryDto>>
                    .Failure(DocumentErrors.NotFound);
            }

            if (!DocumentHelper.CanAccess(document, userId, role))
            {
                return Result<IReadOnlyList<DocumentHistoryDto>>
                    .Failure(DocumentErrors.AccessDenied);
            }

            return Result<IReadOnlyList<DocumentHistoryDto>>.Success(
                document.History
                    .OrderBy(x => x.CreatedAt)
                    .Select(DocumentHelper.MapHistory)
                    .ToList());
        }

        public async Task<Result<DocumentStatisticsDto>> GetStatisticsAsync(string userId, string role, CancellationToken cancellationToken = default)
        {
            if (!DocumentHelper.IsValidCaller(userId, role))
            {
                return Result<DocumentStatisticsDto>.Failure(
                    DocumentErrors.AccessDenied);
            }

            var authorId = role == AppRoles.Manager
                ? null
                : userId;

            var counts = await _repository.GetStatusCountsAsync(
                authorId,
                cancellationToken);

            return Result<DocumentStatisticsDto>.Success(
                new DocumentStatisticsDto
                {
                    Total = counts.Values.Sum(),

                    Pending = counts.GetValueOrDefault(
                        DocumentStatus.PendingApproval),

                    Approved = counts.GetValueOrDefault(
                        DocumentStatus.Approved),

                    Rejected = counts.GetValueOrDefault(
                        DocumentStatus.Rejected)
                });
        }

        public async Task<Result<DocumentDto>> ResubmitAsync(Guid id, ResubmitDocumentRequest request, DocumentUpload upload, string userId, string role, CancellationToken cancellationToken = default)
        {
            if (role != AppRoles.Engineer
                || string.IsNullOrWhiteSpace(userId))
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.AccessDenied);
            }

            if (request.Notes?.Length > 1000)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidInput);
            }

            var document = await _repository.GetForUpdateAsync(
                id,
                cancellationToken);

            if (document is null)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.NotFound);
            }

            if (document.AuthorId != userId)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.AccessDenied);
            }

            if (document.Status != DocumentStatus.Rejected)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidStatus);
            }

            var uploadResult = await _fileStorage.SaveAsync(
                upload,
                cancellationToken);

            if (uploadResult.IsFailure)
            {
                return Result<DocumentDto>.Failure(
                    uploadResult.Error);
            }

            var file = uploadResult.Value;
            var now = DateTime.UtcNow;

            document.CurrentVersion++;
            document.Status = DocumentStatus.PendingApproval;
            document.Feedback = null;
            document.ReviewedById = null;
            document.ReviewedAt = null;
            document.UpdatedAt = now;

            document.Versions.Add(DocumentHelper.CreateVersion(
                document.Id,
                document.CurrentVersion,
                file,
                userId,
                now,
                request.Notes?.Trim()));

            document.History.Add(DocumentHelper.CreateHistory(
                document.Id,
                DocumentAction.Resubmitted,
                userId,
                now,
                request.Notes?.Trim()
                    ?? $"Version {document.CurrentVersion} submitted."));

            bool saved;

            try
            {
                saved = await _repository.SaveChangesAsync(
                    cancellationToken);
            }
            catch
            {
                _fileStorage.Delete(file.StorageKey);

                throw;
            }

            if (!saved)
            {
                _fileStorage.Delete(file.StorageKey);

                return Result<DocumentDto>.Failure(
                    DocumentErrors.ConcurrentModification);
            }

            return await ReloadDocumentAsync(
                id,
                cancellationToken);
        }

        public async Task<Result<DocumentDto>> ReviewAsync(Guid id, ReviewDocumentRequest request, string userId, string role, CancellationToken cancellationToken = default)
        {
            if (role != AppRoles.Manager
                || string.IsNullOrWhiteSpace(userId))
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.AccessDenied);
            }

            if (request.Decision != DocumentStatus.Approved
                && request.Decision != DocumentStatus.Rejected)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidReviewDecision);
            }

            if (request.Remarks?.Length > 1000)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidInput);
            }

            if (request.Decision == DocumentStatus.Rejected
                && string.IsNullOrWhiteSpace(request.Remarks))
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.RejectionCommentRequired);
            }

            var document = await _repository.GetForUpdateAsync(
                id,
                cancellationToken);

            if (document is null)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.NotFound);
            }

            if (document.Status != DocumentStatus.PendingApproval)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidStatus);
            }

            var now = DateTime.UtcNow;

            document.Status = request.Decision;
            document.Feedback = request.Remarks?.Trim();
            document.ReviewedById = userId;
            document.ReviewedAt = now;
            document.UpdatedAt = now;

            var action = request.Decision == DocumentStatus.Approved
                ? DocumentAction.Approved
                : DocumentAction.Rejected;

            document.History.Add(DocumentHelper.CreateHistory(
                document.Id,
                action,
                userId,
                now,
                request.Remarks?.Trim()));

            var saved = await _repository.SaveChangesAsync(
                cancellationToken);

            if (!saved)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.ConcurrentModification);
            }

            return await ReloadDocumentAsync(
                id,
                cancellationToken);

        }

        public async Task<Result<DocumentDto>> SubmitAsync(SubmitDocumentRequest request, DocumentUpload upload, string userId, string role, CancellationToken cancellationToken = default)
        {
            if (role != AppRoles.Engineer
                || string.IsNullOrWhiteSpace(userId))
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.AccessDenied);
            }

            if (string.IsNullOrWhiteSpace(request.Title)
                || request.Title.Length > 250)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidTitle);
            }

            if (request.Description?.Length > 2000)
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidInput);
            }

            if (!Enum.IsDefined(request.Department))
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidDepartment);
            }

            if (!Enum.IsDefined(request.Type))
            {
                return Result<DocumentDto>.Failure(
                    DocumentErrors.InvalidDocumentType);
            }

            var uploadResult = await _fileStorage.SaveAsync(
                upload,
                cancellationToken);

            if (uploadResult.IsFailure)
            {
                return Result<DocumentDto>.Failure(
                    uploadResult.Error);
            }

            var file = uploadResult.Value;
            var now = DateTime.UtcNow;

            var document = new TechnicalDocument
            {
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                Department = request.Department,
                Type = request.Type,
                AuthorId = userId,
                Status = DocumentStatus.PendingApproval,
                CurrentVersion = 1,
                CreatedAt = now,
                UpdatedAt = now
            };

            document.Versions.Add(DocumentHelper.CreateVersion(
                document.Id,
                1,
                file,
                userId,
                now,
                null));

            document.History.Add(DocumentHelper.CreateHistory(
                document.Id,
                DocumentAction.Submitted,
                userId,
                now,
                "Initial document submission."));

            bool saved;

            try
            {
                await _repository.AddAsync(
                    document,
                    cancellationToken);

                saved = await _repository.SaveChangesAsync(
                    cancellationToken);
            }
            catch
            {
                _fileStorage.Delete(file.StorageKey);

                throw;
            }

            if (!saved)
            {
                _fileStorage.Delete(file.StorageKey);

                return Result<DocumentDto>.Failure(
                    DocumentErrors.ConcurrentModification);
            }

            return await ReloadDocumentAsync(
                document.Id,
                cancellationToken);
        }



        private async Task<Result<DocumentDto>> ReloadDocumentAsync(Guid id,CancellationToken cancellationToken)
        {
            var document = await _repository.GetByIdAsync(id,cancellationToken);

            if (document is null)
            {
                return Result<DocumentDto>.Failure(DocumentErrors.NotFound);
            }

            return Result<DocumentDto>.Success(DocumentHelper.MapDocument(document));
        }
    }
}

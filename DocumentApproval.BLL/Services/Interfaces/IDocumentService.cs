using DocumentApproval.BLL.Common.Results;
using DocumentApproval.BLL.DTOs.Documents;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Services.Interfaces
{
    public interface IDocumentService
    {
        Task<Result<IReadOnlyList<DocumentDto>>> GetAllAsync(
            string userId,
            string role,
            DocumentFilterRequest filter,
            CancellationToken cancellationToken = default);

        Task<Result<DocumentDto>> GetByIdAsync(
            Guid id,
            string userId,
            string role,
            CancellationToken cancellationToken = default);

        Task<Result<DocumentDto>> SubmitAsync(
            SubmitDocumentRequest request,
            DocumentUpload upload,
            string userId,
            string role,
            CancellationToken cancellationToken = default);

        Task<Result<DocumentDto>> ReviewAsync(
            Guid id,
            ReviewDocumentRequest request,
            string userId,
            string role,
            CancellationToken cancellationToken = default);

        Task<Result<DocumentDto>> ResubmitAsync(
            Guid id,
            ResubmitDocumentRequest request,
            DocumentUpload upload,
            string userId,
            string role,
            CancellationToken cancellationToken = default);

        Task<Result<DocumentFileDto>> GetFileAsync(
            Guid id,
            int? version,
            string userId,
            string role,
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<DocumentHistoryDto>>> GetHistoryAsync(
            Guid id,
            string userId,
            string role,
            CancellationToken cancellationToken = default);

        Task<Result<DocumentStatisticsDto>> GetStatisticsAsync(
            string userId,
            string role,
            CancellationToken cancellationToken = default);
    }
}

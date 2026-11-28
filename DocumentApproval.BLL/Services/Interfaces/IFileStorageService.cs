using DocumentApproval.BLL.Common.Results;
using DocumentApproval.BLL.DTOs.Documents;
using DocumentApproval.DAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Services.Interfaces
{
    public sealed record StoredFile(
        string StorageKey,
        string FileName,
        FileFormat FileFormat,
        string ContentType,
        long FileSize);

    public interface IFileStorageService
    {
        Task<Result<StoredFile>> SaveAsync(DocumentUpload upload,CancellationToken cancellationToken = default);
        Stream? OpenRead(string storageKey);
        void Delete(string storageKey);
    }
}

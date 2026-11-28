using DocumentApproval.BLL.Common.Errors;
using DocumentApproval.BLL.Common.Results;
using DocumentApproval.BLL.DTOs.Documents;
using DocumentApproval.BLL.Services.Interfaces;
using DocumentApproval.BLL.Settings;
using DocumentApproval.DAL.Data.Entities.Enums;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Services.Classes
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _rootPath;
        private readonly long _maxFileSize;

        public FileStorageService(IOptions<FileStorageSettings> options)
        {
            _rootPath = Path.GetFullPath(options.Value.RootPath);

            _maxFileSize = options.Value.MaxFileSizeBytes;

            Directory.CreateDirectory(_rootPath);
        }
        public void Delete(string storageKey)
        {
            File.Delete(ResolvePath(storageKey));
        }

        public Stream? OpenRead(string storageKey)
        {
            var path = ResolvePath(storageKey);

            try
            {
                return new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read);
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
        }

        public async Task<Result<StoredFile>> SaveAsync(DocumentUpload upload, CancellationToken cancellationToken = default)
        {
            if (upload.Length <= 0)
            {
                return Result<StoredFile>.Failure(
                    DocumentErrors.FileRequired);
            }

            if (upload.Length > _maxFileSize)
            {
                return Result<StoredFile>.Failure(
                    DocumentErrors.FileTooLarge);
            }

            var fileName = Path.GetFileName(
                upload.FileName.Replace('\\', '/'));

            if (string.IsNullOrWhiteSpace(fileName)
                || fileName.Length > 255)
            {
                return Result<StoredFile>.Failure(
                    DocumentErrors.InvalidInput);
            }

            var extension = Path.GetExtension(fileName)
                .ToLowerInvariant();

            var format = extension switch
            {
                ".pdf" => FileFormat.PDF,
                ".png" => FileFormat.PNG,
                ".jpg" => FileFormat.JPG,
                ".jpeg" => FileFormat.JPEG,
                _ => (FileFormat?)null
            };

            if (!format.HasValue)
            {
                return Result<StoredFile>.Failure(
                    DocumentErrors.InvalidFileFormat);
            }

            var header = new byte[8];

            var bytesRead = await upload.Content.ReadAtLeastAsync(
                header,
                header.Length,
                throwOnEndOfStream: false,
                cancellationToken: cancellationToken);

            if (!IsValidSignature(
                format.Value, header, bytesRead))
            {
                return Result<StoredFile>.Failure(
                    DocumentErrors.InvalidFileFormat);
            }

            var contentType = format.Value switch
            {
                FileFormat.PDF => "application/pdf",
                FileFormat.PNG => "image/png",
                _ => "image/jpeg"
            };

            var storageKey = $"{Guid.NewGuid():N}{extension}";

            var path = ResolvePath(storageKey);

            long totalBytes = bytesRead;

            try
            {
                await using (var stream = new FileStream(
                    path,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 81920,
                    useAsync: true))
                {
                    await stream.WriteAsync(
                        header.AsMemory(0, bytesRead),
                        cancellationToken);

                    var buffer = new byte[81920];

                    int read;

                    while ((read = await upload.Content.ReadAsync(
                        buffer.AsMemory(),
                        cancellationToken)) > 0)
                    {
                        totalBytes += read;

                        if (totalBytes > _maxFileSize)
                        {
                            break;
                        }

                        await stream.WriteAsync(
                            buffer.AsMemory(0, read),
                            cancellationToken);
                    }
                }

                if (totalBytes > _maxFileSize)
                {
                    Delete(storageKey);

                    return Result<StoredFile>.Failure(
                        DocumentErrors.FileTooLarge);
                }

                return Result<StoredFile>.Success(
                    new StoredFile(
                        storageKey,
                        fileName,
                        format.Value,
                        contentType,
                        totalBytes));
            }
            catch
            {
                Delete(storageKey);

                throw;
            }
        }
        

        private string ResolvePath(string storageKey)
        {
            if (string.IsNullOrWhiteSpace(storageKey)
                || storageKey != Path.GetFileName(storageKey)
                || storageKey.Contains('/')
                || storageKey.Contains('\\')
                || storageKey is "." or "..")
            {
                throw new InvalidOperationException(
                    "Invalid file storage key.");
            }

            return Path.Combine(_rootPath, storageKey);
        }

        private static bool IsValidSignature(FileFormat format,byte[] header,int length)
        {
            var signature = header.AsSpan(0, length);

            return format switch
            {
                FileFormat.PDF =>
                    signature.StartsWith("%PDF-"u8),

                FileFormat.PNG =>
                    signature.StartsWith(
                        new byte[]
                        {
                            137, 80, 78, 71,
                            13, 10, 26, 10
                        }),

                FileFormat.JPG or FileFormat.JPEG =>
                    signature.StartsWith(
                        new byte[] { 0xFF, 0xD8, 0xFF }),

                _ => false
            };
        }
    }
}

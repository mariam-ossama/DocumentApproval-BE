using DocumentApproval.BLL.Common.Errors;
using DocumentApproval.BLL.Common.Results;
using DocumentApproval.BLL.DTOs.Documents;
using DocumentApproval.BLL.Services.Interfaces;
using DocumentApproval.DAL.Data.Entities;
using DocumentApproval.DAL.Data.Entities.Enums;
using DocumentApproval.DAL.Repositories.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Services.Helpers
{
    public static class DocumentHelper
    {
        public static bool IsValidCaller(string userId,string role)
        {
            return !string.IsNullOrWhiteSpace(userId)
                && (role == AppRoles.Engineer
                    || role == AppRoles.Manager);
        }

        public static bool CanAccess(TechnicalDocument document,string userId,string role)
        {
            if (!IsValidCaller(userId, role))
                return false;

            return role == AppRoles.Manager
                || document.AuthorId == userId;
        }

        public static DocumentVersion CreateVersion(
            Guid documentId,
            int version,
            StoredFile file,
            string userId,
            DateTime now,
            string? notes)
        {
            return new DocumentVersion
            {
                DocumentId = documentId,
                VersionNumber = version,
                FileName = file.FileName,
                StorageKey = file.StorageKey,
                FileFormat = file.FileFormat,
                ContentType = file.ContentType,
                FileSize = file.FileSize,
                UploadedById = userId,
                UploadedAt = now,
                Notes = notes
            };
        }

        public static DocumentHistory CreateHistory(
            Guid documentId,
            DocumentAction action,
            string userId,
            DateTime now,
            string? remarks)
        {
            return new DocumentHistory
            {
                DocumentId = documentId,
                Action = action,
                PerformedById = userId,
                CreatedAt = now,
                Remarks = remarks
            };
        }

        public static DocumentDto MapDocument(TechnicalDocument document)
        {
            var currentFile = document.Versions.Single(x => x.VersionNumber == document.CurrentVersion);

            return new DocumentDto
            {
                Id = document.Id,
                Title = document.Title,
                Description = document.Description,
                Department = document.Department.ToString(),

                Type = document.Type switch
                {
                    DocumentType.GeologicalReport =>
                        "Geological Report",

                    DocumentType.SeismicInterpretation =>
                        "Seismic Interpretation",

                    DocumentType.WellLog =>
                        "Well Log",

                    DocumentType.DrillingProgram =>
                        "Drilling Program",

                    DocumentType.MonthlyProductionReport =>
                        "Monthly Production Report",

                    _ => document.Type.ToString()
                },

                Status = document.Status ==
                    DocumentStatus.PendingApproval
                        ? "Pending Approval"
                        : document.Status.ToString(),

                AuthorId = document.AuthorId,
                AuthorName = document.Author.FullName,
                FileName = currentFile.FileName,
                FileFormat = currentFile.FileFormat.ToString(),
                FileSize = currentFile.FileSize,
                FileUrl = $"/api/documents/{document.Id}/file",
                Version = document.CurrentVersion,
                Feedback = document.Feedback,
                ReviewedBy = document.ReviewedBy?.FullName,
                ReviewedAt = document.ReviewedAt,
                SubmittedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt,

                Versions = document.Versions
                    .OrderByDescending(x => x.VersionNumber)
                    .Select(MapVersion)
                    .ToList(),

                History = document.History
                    .OrderBy(x => x.CreatedAt)
                    .Select(MapHistory)
                    .ToList()
            };
        }

        public static DocumentVersionDto MapVersion(DocumentVersion version)
        {
            return new DocumentVersionDto
            {
                Version = version.VersionNumber,
                FileName = version.FileName,
                FileFormat = version.FileFormat.ToString(),
                FileSize = version.FileSize,
                UploadedAt = version.UploadedAt,
                UploadedBy = version.UploadedBy.FullName,
                Notes = version.Notes
            };
        }

        public static DocumentHistoryDto MapHistory(DocumentHistory history)
        {
            return new DocumentHistoryDto
            {
                Id = history.Id,

                Action = history.Action switch
                {
                    DocumentAction.Submitted =>
                        "Document submitted",

                    DocumentAction.Resubmitted =>
                        "Corrected version submitted",

                    _ => history.Action.ToString()
                },

                PerformedBy = history.PerformedBy.FullName,
                Timestamp = history.CreatedAt,
                Remarks = history.Remarks
            };
        }
    }
}

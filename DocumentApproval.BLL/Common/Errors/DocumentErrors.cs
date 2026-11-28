using DocumentApproval.BLL.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Common.Errors
{
    public static class DocumentErrors
    {
        public static readonly Error NotFound =
            Error.NotFound(
                "Document.NotFound",
                "The requested document was not found.");

        public static readonly Error AccessDenied =
            Error.Forbidden(
                "Document.AccessDenied",
                "You are not authorized to access this document.");

        public static readonly Error InvalidStatus =
            Error.Conflict(
                "Document.InvalidStatus",
                "The document status does not allow this operation.");

        public static readonly Error InvalidTitle =
            Error.Validation(
                "Document.InvalidTitle",
                "A valid document title is required.");

        public static readonly Error InvalidDepartment =
            Error.Validation(
                "Document.InvalidDepartment",
                "The selected department is invalid.");

        public static readonly Error InvalidDocumentType =
            Error.Validation(
                "Document.InvalidType",
                "The selected document type is invalid.");

        public static readonly Error RejectionCommentRequired =
            Error.Validation(
                "Document.RejectionCommentRequired",
                "A rejection comment is required.");

        public static readonly Error InvalidFileFormat =
            Error.Validation(
                "Document.InvalidFileFormat",
                "Only valid PDF, PNG, JPG and JPEG files are allowed.");

        public static readonly Error FileTooLarge =
            Error.Validation(
                "Document.FileTooLarge",
                "The file exceeds the maximum allowed size.");

        public static readonly Error FileRequired =
            Error.Validation(
                "Document.FileRequired",
                "A non-empty document file is required.");

        public static readonly Error FileNotFound =
            Error.NotFound(
                "Document.FileNotFound",
                "The requested document file was not found.");

        public static readonly Error InvalidReviewDecision =
            Error.Validation(
                "Document.InvalidReviewDecision",
                "The review decision must be Approved or Rejected.");

        public static readonly Error ConcurrentModification =
            Error.Conflict(
                "Document.ConcurrentModification",
                "The document was modified by another request. Refresh and try again.");

        public static readonly Error InvalidInput =
            Error.Validation(
                "Document.InvalidInput",
                "One or more document fields are invalid.");
    }
}

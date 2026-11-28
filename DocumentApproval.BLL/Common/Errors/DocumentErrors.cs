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
                "You do not have permission to access this document.");

        public static readonly Error InvalidStatus =
            Error.Conflict(
                "Document.InvalidStatus",
                "The document is not in a valid status for this operation.");

        public static readonly Error RejectionCommentRequired =
            Error.Validation(
                "Document.RejectionCommentRequired",
                "A rejection comment is required.");

        public static readonly Error InvalidFileFormat =
            Error.Validation(
                "Document.InvalidFileFormat",
                "Only PDF, PNG, JPG and JPEG files are supported.");

        public static readonly Error FileTooLarge =
            Error.Validation(
                "Document.FileTooLarge",
                "The uploaded file exceeds the maximum allowed size.");

        public static readonly Error FileRequired =
            Error.Validation(
                "Document.FileRequired",
                "A document attachment is required.");

        public static readonly Error InvalidReviewDecision =
            Error.Validation(
                "Document.InvalidReviewDecision",
                "The review decision must be Approved or Rejected.");

        public static readonly Error ConcurrentModification =
            Error.Conflict(
                "Document.ConcurrentModification",
                "The document was modified by another user. Please reload and try again.");
    }
}

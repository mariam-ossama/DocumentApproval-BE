using DocumentApproval.BLL.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Common.Errors
{
    public static class AuthErrors
    {
        public static readonly Error InvalidCredentials =
            Error.Unauthorized(
                "Auth.InvalidCredentials",
                "Invalid username or password, or the account is unavailable.");

        public static readonly Error InvalidUser =
            Error.Unauthorized(
                "Auth.InvalidUser",
                "The authenticated user is unavailable.");

        public static readonly Error InvalidRole =
            Error.Forbidden(
                "Auth.InvalidRole",
                "The user does not have a valid application role.");
    }
}

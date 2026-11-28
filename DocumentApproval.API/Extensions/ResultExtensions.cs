using DocumentApproval.BLL.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace DocumentApproval.API.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new OkObjectResult(result.Value);
            }
            return CreateErrorResponse(result.Error);
        }

        public static IActionResult ToActionResult(this Result result)
        {
            if (result.IsSuccess)
            {
                return new NoContentResult();
            }

            return CreateErrorResponse(result.Error);
        }

        public static IActionResult ToCreatedResult<T>(this Result<T> result,string location)
        {
            if (result.IsSuccess)
            {
                return new CreatedResult(location,result.Value);
            }

            return CreateErrorResponse(result.Error);
        }

        private static IActionResult CreateErrorResponse(Error error)
        {
            var statusCode = error.Type switch
            {
                ErrorType.Validation =>
                    StatusCodes.Status400BadRequest,

                ErrorType.Unauthorized =>
                    StatusCodes.Status401Unauthorized,

                ErrorType.Forbidden =>
                    StatusCodes.Status403Forbidden,

                ErrorType.NotFound =>
                    StatusCodes.Status404NotFound,

                ErrorType.Conflict =>
                    StatusCodes.Status409Conflict,

                _ =>
                    StatusCodes.Status500InternalServerError
            };

            var title = error.Type switch
            {
                ErrorType.Validation =>
                    "Validation error",

                ErrorType.Unauthorized =>
                    "Unauthorized",

                ErrorType.Forbidden =>
                    "Forbidden",

                ErrorType.NotFound =>
                    "Resource not found",

                ErrorType.Conflict =>
                    "Conflict",

                _ =>
                    "Internal server error"
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,

                Title = title,

                Detail = statusCode ==
                    StatusCodes.Status500InternalServerError
                        ? "An unexpected error occurred."
                        : error.Message
            };

            problemDetails.Extensions["code"] =
                statusCode == StatusCodes.Status500InternalServerError
                    ? "Server.InternalError"
                    : error.Code;

            var response = new ObjectResult(problemDetails)
            {
                StatusCode = statusCode
            };

            response.ContentTypes.Add(
                "application/problem+json");

            return response;
        }
    }
}

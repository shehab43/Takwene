using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Domain.Common;

namespace Web.Api.Extensions
{
    public static class ResultExtensions
    {
        public static TOut Match<TOut>(
               this Result result, 
               Func<TOut> onSuccess,
               Func<Result, TOut> onFailure)
        {
            return result.IsSuccess ? onSuccess() : onFailure(result);
        }

        public static TOut Match<TIn,TOut>(
               this Result<TIn> result, 
               Func<TIn,TOut> onSuccess,
               Func<Result<TIn>, TOut> onFailure)
        {
            return result.IsSuccess ? onSuccess(result.Value) : onFailure(result);
        }

        /// <summary>
        /// Converts a failed Result to an IActionResult with ProblemDetails.
        /// </summary>
        public static IActionResult ToProblemDetails(this Result result)
        {
            if (result.IsSuccess)
            {
                throw new InvalidOperationException("Cannot convert a successful result to problem details.");
            }

            var problemDetails = new ProblemDetails
            {
                Title = GetTitle(result.Error),
                Detail = result.Error.Description,
                Type = GetType(result.Error.Type),
                Status = GetStatusCode(result.Error.Type)
            };
            problemDetails.Extensions["errors"] = BuildErrorsPayload(result.Error);
            return new ObjectResult(problemDetails)
            {
                StatusCode = GetStatusCode(result.Error.Type)
            };
        }

        /// <summary>
        /// Converts a failed Result<T> to an IActionResult with ProblemDetails.
        /// </summary>
        public static IActionResult ToProblemDetails<T>(this Result<T> result)
        {
            if (result.IsSuccess)
            {
                throw new InvalidOperationException("Cannot convert a successful result to problem details.");
            }

            var problemDetails = new ProblemDetails
            {
                Title = GetTitle(result.Error),
                Detail = result.Error.Description,
                Type = GetType(result.Error.Type),
                Status = GetStatusCode(result.Error.Type)
            };
            problemDetails.Extensions["errors"] = BuildErrorsPayload(result.Error);
            return new ObjectResult(problemDetails)
            {
                StatusCode = GetStatusCode(result.Error.Type)
            };
        }

        private static string GetTitle(Error error) =>
            error.Type switch
            {
                var t when t == ErrorType.Validation => error.Code,
                var t when t == ErrorType.Problem => error.Code,
                var t when t == ErrorType.NotFound => error.Code,
                var t when t == ErrorType.Conflict => error.Code,
                var t when t == ErrorType.Unauthorized => error.Code,
                var t when t == ErrorType.Forbidden => error.Code,
                _ => "Server failure"
            };

        private static string GetType(ErrorType errorType) =>
            errorType switch
            {
                var t when t == ErrorType.Validation => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                var t when t == ErrorType.Problem => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                var t when t == ErrorType.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                var t when t == ErrorType.Conflict => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                var t when t == ErrorType.Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
                var t when t == ErrorType.Forbidden => "https://tools.ietf.org/html/rfc7231#section-6.5.3",
                _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
            };

        private static int GetStatusCode(ErrorType errorType) =>
            errorType switch
            {
                var t when t == ErrorType.Validation || t == ErrorType.Problem => StatusCodes.Status400BadRequest,
                var t when t == ErrorType.NotFound => StatusCodes.Status404NotFound,
                var t when t == ErrorType.Conflict => StatusCodes.Status409Conflict,
                var t when t == ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                var t when t == ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

        // Validation: full Error[] from ValidationError; otherwise one summary item (e.g. 409 conflict).
        private static object BuildErrorsPayload(Error error)
        {
            if (error is ValidationError validationError)
            {
                return validationError.Errors.Select(MapError).ToArray();
            }

            return new[]
            {
                MapError(error)
            };
        }

        private static object MapError(Error error) => new
        {
            code = error.Code,
            description = error.Description,
            type = error.Type.Value
        };
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Domain.Common;

namespace Web.Api.Infrastructure;

public static class CustomResults
{
    public static ObjectResult Problem(this Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException();
        }

        var statusCode = GetStatusCode(result.Error.Type);

        var problemDetails = new ProblemDetails
        {
            Title = GetTitle(result.Error),
            Detail = GetDetail(result.Error),
            Type = GetType(result.Error.Type),
            Status = statusCode
        };

        var extensions = GetErrors(result);
        if (extensions is not null)
        {
            foreach (var kvp in extensions)
            {
                problemDetails.Extensions[kvp.Key] = kvp.Value;
            }
        }

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }

    public static ObjectResult Problem<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException();
        }

        var statusCode = GetStatusCode(result.Error.Type);

        var problemDetails = new ProblemDetails
        {
            Title = GetTitle(result.Error),
            Detail = GetDetail(result.Error),
            Type = GetType(result.Error.Type),
            Status = statusCode
        };

        var extensions = GetErrors(result);
        if (extensions is not null)
        {
            foreach (var kvp in extensions)
            {
                problemDetails.Extensions[kvp.Key] = kvp.Value;
            }
        }

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }

        static string GetTitle(Error error) =>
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

        static string GetDetail(Error error) =>
            error.Type switch
            {
                var t when t == ErrorType.Validation => error.Description,
                var t when t == ErrorType.Problem => error.Description,
                var t when t == ErrorType.NotFound => error.Description,
                var t when t == ErrorType.Conflict => error.Description,
                var t when t == ErrorType.Unauthorized => error.Description,
                var t when t == ErrorType.Forbidden => error.Description,
                _ => "An unexpected error occurred"
            };

        static string GetType(ErrorType errorType) =>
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

        static int GetStatusCode(ErrorType errorType) =>
            errorType switch
            {
                var t when t == ErrorType.Validation || t == ErrorType.Problem => StatusCodes.Status400BadRequest,
                var t when t == ErrorType.NotFound => StatusCodes.Status404NotFound,
                var t when t == ErrorType.Conflict => StatusCodes.Status409Conflict,
                var t when t == ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                var t when t == ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

        static Dictionary<string, object?>? GetErrors(Result result)
        {
            if (result.Error is not ValidationError validationError)
            {
                return null;
            }

            return new Dictionary<string, object?>
            {
                { "errors", validationError.Errors }
            };
        }

        static Dictionary<string, object?>? GetErrors<T>(Result<T> result)
        {
            if (result.Error is not ValidationError validationError)
            {
                return null;
            }

            return new Dictionary<string, object?>
            {
                { "errors", validationError.Errors }
            };
        }
    
}

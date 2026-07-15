using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.Common;
using TaskManager.Domain.Errors;

namespace TaskManager.Api.Common
{
    public static class ResultExtensions
    {
        public static IActionResult ToProblem(this Result result)
        {
            if (result.IsSuccess)
                throw new InvalidOperationException("Cannot convert a successful result to a problem response.");

            var statusCode = result.Error == TaskErrors.NotFound
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status400BadRequest;

            return new ObjectResult(new ProblemDetails
            {
                Title = result.Error.Code,
                Detail = result.Error.Message,
                Status = statusCode,
            })
            {
                StatusCode = statusCode,
            };
        }
    }
}

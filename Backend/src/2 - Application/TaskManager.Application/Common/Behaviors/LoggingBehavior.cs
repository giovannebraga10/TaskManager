using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using TaskManager.Domain.Common;

namespace TaskManager.Application.Common.Behaviors
{
    public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
        where TResponse : Result
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;
            var stopwatch = Stopwatch.StartNew();

            logger.LogInformation("Handling {RequestName}", requestName);

            var response = await next();

            stopwatch.Stop();

            if (response.IsSuccess)
            {
                logger.LogInformation(
                    "Handled {RequestName} successfully in {ElapsedMilliseconds}ms",
                    requestName,
                    stopwatch.ElapsedMilliseconds);
            }
            else
            {
                logger.LogWarning(
                    "Handled {RequestName} with failure {ErrorCode} in {ElapsedMilliseconds}ms: {ErrorMessage}",
                    requestName,
                    response.Error.Code,
                    stopwatch.ElapsedMilliseconds,
                    response.Error.Message);
            }

            return response;
        }
    }
}

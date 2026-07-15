using FluentValidation;
using MediatR;
using TaskManager.Domain.Common;

namespace TaskManager.Application.Common.Behaviors
{
    public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
        where TResponse : Result
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);

            var failures = validators
                .Select(validator => validator.Validate(context))
                .SelectMany(result => result.Errors)
                .Where(failure => failure is not null)
                .ToList();

            if (failures.Count == 0)
                return await next();

            var error = new DomainError(
                "Validation.Failed",
                string.Join(" ", failures.Select(f => f.ErrorMessage)));

            return CreateFailureResponse(error);
        }

        private static TResponse CreateFailureResponse(DomainError error)
        {
            var responseType = typeof(TResponse);

            if (responseType == typeof(Result))
                return (TResponse)(object)Result.Failure(error);

            var failureMethod = responseType.GetMethod(nameof(Result.Failure), [typeof(DomainError)])!;
            return (TResponse)failureMethod.Invoke(null, [error])!;
        }
    }
}

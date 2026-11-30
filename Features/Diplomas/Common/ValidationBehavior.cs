using exam_system.Features.Shared.Results;
using FluentValidation;
using MediatR;
using System.Reflection;

namespace exam_system.Features.Diplomas.Common
{
    // Runs every FluentValidation validator for the request BEFORE its handler.
    // Invalid input never reaches the handler and comes back as a failed Result carrying a ValidationError.
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
        where TResponse : RequestResponse
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        // MediatR 11 parameter order. On MediatR 12+ it is (request, next, cancellationToken).
        public async Task<TResponse> Handle(
            TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();
            if (failures.Count == 0)
                return await next();

            var errors = failures
                .GroupBy(f => f.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).Distinct().ToArray());

            return CreateFailure(Error.Validation("Validation Error", "Validation error occurred"));
        }

        // TResponse is either Result or Result<T>; build the matching failed instance.
        private static TResponse CreateFailure(Error error)
        {
            if (typeof(TResponse) == typeof(RequestResponse))
                return (TResponse)(object)RequestResponse.Fail(error);

            var failMethod = typeof(TResponse).GetMethod(
                nameof(RequestResponse.Fail),
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(Error[]) },
                null)
                ?? throw new InvalidOperationException($"{typeof(TResponse).Name} does not expose a compatible Fail method.");

            var failure = failMethod.Invoke(null, new object[] { new[] { error } });
            return failure is TResponse response
                ? response
                : throw new InvalidOperationException($"The Fail method did not return {typeof(TResponse).Name}.");
        }

    }
}

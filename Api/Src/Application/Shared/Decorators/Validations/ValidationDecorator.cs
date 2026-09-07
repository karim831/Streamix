using Application.Shared.Contracts.Handlers;
using Domain.Shared.Results;
using Domain.Shared.Results.Errors;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Shared.Decorators.Validations;

internal static class ValidationDecorator
{

    internal class CommandHandler<TCommand>(
        IEnumerable<IValidator<TCommand>> validators,
        ICommandHandler<TCommand> handler)
        : ICommandHandler<TCommand> 
        where TCommand : Command
    {
        public async Task<Result> HandleAsync(TCommand command, CancellationToken ct)
        {
            var failures = await ValidateAsync(command, validators, ct);

            if(failures.Length == 0)
                return await handler.HandleAsync(command, ct);

            return failures.ToValidationError();
        }
    }

    internal class CommandHandler<TCommand, TResponse>(
        IEnumerable<IValidator<TCommand>> validators,
        ICommandHandler<TCommand, TResponse> handler) 
        : ICommandHandler<TCommand, TResponse> 
        where TCommand : Command
        where TResponse : Response
    {
        public async Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken ct)
        {
            var failures = await ValidateAsync(command, validators, ct);

            if(failures.Length == 0)
                return await handler.HandleAsync(command, ct);

            return failures.ToValidationError();
        }
    }



    private static async Task<ValidationFailure[]> ValidateAsync<TCommand>(
        TCommand command,
        IEnumerable<IValidator<TCommand>> validators,
        CancellationToken ct
    )
    {
        var validatorArray = validators.ToArray();
        
        if (validatorArray.Length == 0)
            return [];
        
        var context = new ValidationContext<TCommand>(command);

        var validationResults = await Task.WhenAll(validatorArray.Select(v => v.ValidateAsync(context, ct)));
    
        var validationFailures = validationResults.Where(r => !r.IsValid).SelectMany(r => r.Errors).ToArray();

        return validationFailures;
    }

    private static ValidationProblemError ToValidationError(this ValidationFailure[] failures) => 
        new(
            failures.GroupBy(f => f.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray())
        );
}
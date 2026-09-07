using Domain.Shared.Results;

namespace Application.Shared.Contracts.Handlers;

public interface ICommandHandler<in TCommand> where TCommand : Command
{
    Task<Result> HandleAsync(TCommand command, CancellationToken ct);
}

public interface ICommandHandler<in TCommand, TResponse> 
    where TCommand : Command
    where TResponse : Response
{
    Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken ct);
}
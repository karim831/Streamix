using Domain.Shared.Results;

namespace Application.Shared.Contracts.Cqrs;
public interface ICommandHandler<in TCommand> where TCommand : Command
{
    Task<Result> Handle(TCommand command, CancellationToken ct);
}


public interface ICommandHandler<in TCommand, TResponse> 
    where TCommand : Command
    where TResponse : Response
{
    Task<Result<TResponse>> Handle(TCommand command, CancellationToken ct);
}
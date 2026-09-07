namespace Application.Shared.Contracts.Decorations;

public abstract class HandlerDecoration<THandler> : IHandlerDecoration
    where THandler : class
{
    public Type HandlerType { get; } = typeof(THandler);

    public abstract Type[] Decorators { get; }
}
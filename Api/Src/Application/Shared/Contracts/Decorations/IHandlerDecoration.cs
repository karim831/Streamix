namespace Application.Shared.Contracts.Decorations;

public interface IHandlerDecoration
{
    Type HandlerType { get; }
    Type[] Decorators { get; }
}
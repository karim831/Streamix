namespace Domain.Shared;

public abstract class Entity : IEntity
{
    public Guid Id { get; init; }
}

public interface IEntity
{
    public Guid Id { get; }
}
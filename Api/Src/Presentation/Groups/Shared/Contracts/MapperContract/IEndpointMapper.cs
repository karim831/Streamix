namespace Presentation.Groups.Shared.Contracts.MapperContract;

public interface IEndpointMapper
{
    void MapEndpoint(IEndpointRouteBuilder parent);
}

public interface IEndpointGroupMapper
{
    RouteGroupBuilder MapGroup(IEndpointRouteBuilder parent);
}

public interface IEndpointGroupMapper<TParent>
    : IEndpointGroupMapper
    where TParent : IEndpointGroupMapper
{
}

public interface IEndpointMapper<TParent>
    : IEndpointMapper
    where TParent : IEndpointGroupMapper
{
}
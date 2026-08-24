using Presentation.Groups.Shared.Contracts;
using Presentation.Groups.Shared.Contracts.MapperContract;

namespace Presentation.Groups;

internal sealed class DefaultMapper : IEndpointGroupMapper
{
    public RouteGroupBuilder MapGroup(IEndpointRouteBuilder parent) 
        => parent
            .NewVersionedApi()
            .MapGroup("/api/v{version:apiVersion}")
            .HasApiVersion(1);
        
}
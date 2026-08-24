using Presentation.Groups.Shared.Contracts;
using Presentation.Groups.Shared.Contracts.MapperContract;

namespace Presentation.Groups.AuthGroup;

internal sealed class AuthEndpointMapper : IEndpointGroupMapper<DefaultMapper>
{
    public RouteGroupBuilder MapGroup(IEndpointRouteBuilder parent)
        => parent.MapGroup("/auth")
            .WithTags("Auth");
}


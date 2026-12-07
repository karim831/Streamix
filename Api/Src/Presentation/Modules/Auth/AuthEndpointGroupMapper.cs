using Presentation.Shared.Endpoints;

namespace Presentation.Modules.Auth;

internal sealed class AuthEndpointGroupMapper : IEndpointGroupMapper<DefaultMapper>
{
    public RouteGroupBuilder MapGroup(IEndpointRouteBuilder parent)
        => parent.MapGroup("/auth")
            .WithTags("Auth");
}


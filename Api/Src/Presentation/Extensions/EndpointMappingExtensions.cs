using MassTransit.Internals;
using Presentation.Groups.Shared.Contracts;
using Presentation.Groups.Shared.Contracts.MapperContract;

namespace Presentation.Extensions;

public static class EndpointMappingExtensions
{
    public static IApplicationBuilder MapEndpoints(this WebApplication app)
    {
        var types = AssemblyRef.Ref
            .GetTypes()
            .Where(t => t.IsConcrete())
            .ToArray();

        var groupTypes = types
            .Where(IsGroupMapper)
            .ToArray();

        var endpointTypes = types
            .Where(IsEndpointMapper)
            .ToArray();
        
        var rootGroups = groupTypes
            .Where(t => GetParentGroup(t) is null)
            .ToArray();

        foreach (var rootGroup in rootGroups)
        {
            MapGroup(
                rootGroup,
                app,
                groupTypes,
                endpointTypes);
        }

        return app;
    }

    private static void MapGroup(
        Type groupType,
        IEndpointRouteBuilder parent,
        Type[] groupTypes,
        Type[] endpointTypes)
    {
        var endpointGroupMapper = (IEndpointGroupMapper)(Activator.CreateInstance(groupType) 
                                                         ?? throw new InvalidOperationException(
                                                             $"Type {groupType} can't be initiated!"));

        var group = endpointGroupMapper.MapGroup(parent);
        
        foreach (var endpointType in endpointTypes)
        {
            var endpointParent = GetParentGroup(endpointType);
            
            if(groupType != endpointParent)
                continue;
            
            var endpointMapper = (IEndpointMapper)(Activator.CreateInstance(endpointType)
                                                   ?? throw new InvalidOperationException(
                                                       $"Type {endpointType} can't be initiated"));
            
            endpointMapper.MapEndpoint(group);
        }

        foreach (var childGroupType in groupTypes)
        {
            var groupParent = GetParentGroup(childGroupType);
            
            if(groupType != groupParent)
                continue;

            MapGroup(
                childGroupType, 
                group,
                groupTypes, 
                endpointTypes);
        }
    }

    private static Type? GetParentGroup(Type type)
    {
        var parents = type
            .GetInterfaces()
            .Where(i =>
                i.IsGenericType &&
                (
                    i.GetGenericTypeDefinition() == typeof(IEndpointGroupMapper<>) ||
                    i.GetGenericTypeDefinition() == typeof(IEndpointMapper<>)
                ))
            .Select(i => i.GetGenericArguments()[0])
            .Distinct()
            .ToArray();

        if (parents.Length > 1)
        {
            throw new InvalidOperationException(
                $"Type '{type.FullName}' has multiple parents: " +
                $"{string.Join(", ", parents.Select(x => x.FullName))}");
        }

        return parents.SingleOrDefault();
    }
    

    private static bool IsGroupMapper(Type type)
        => type.IsAssignableTo(typeof(IEndpointGroupMapper));

    private static bool IsEndpointMapper(Type type)
        => type.GetInterfaces()
            .Any(i =>
                i.IsGenericType &&
                i.GetGenericTypeDefinition() == typeof(IEndpointMapper<>));
}
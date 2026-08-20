using System.Reflection;

namespace Infrastructure;

public static class AssemblyRef
{
    public static Assembly Ref => typeof(AssemblyRef).Assembly;
}
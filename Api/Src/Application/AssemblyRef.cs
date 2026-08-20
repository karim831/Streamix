using System.Reflection;

namespace Application;

public static class AssemblyRef
{
    public static Assembly Ref => typeof(AssemblyRef).Assembly;
}
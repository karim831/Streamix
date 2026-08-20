using System.Reflection;

namespace Presentation;

public static class AssemblyRef
{
    public static Assembly Ref => typeof(AssemblyRef).Assembly;
}
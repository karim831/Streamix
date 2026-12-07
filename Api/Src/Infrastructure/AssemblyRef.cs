using System.Reflection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Streamix.Tests")]

namespace Infrastructure;

public static class AssemblyRef
{
    public static Assembly Ref => typeof(AssemblyRef).Assembly;
}

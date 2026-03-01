using System.Reflection;

namespace Finance.Modules.Imports.Application;

public static class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}

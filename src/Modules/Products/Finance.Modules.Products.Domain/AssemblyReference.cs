using System.Reflection;

namespace Finance.Modules.Products.Domain;

internal static class AssemblyReference
{
    internal static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}

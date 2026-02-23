using System.Reflection;

namespace Finance.Modules.Products.Presentation;

public static class AssemblyReference
{
    public static Assembly Assembly => typeof(AssemblyReference).Assembly;
}

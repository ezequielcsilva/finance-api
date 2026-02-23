using System.Reflection;

namespace Finance.Modules.Products.Application;

public static class AssemblyReference
{
    public static Assembly Assembly => typeof(AssemblyReference).Assembly;
}

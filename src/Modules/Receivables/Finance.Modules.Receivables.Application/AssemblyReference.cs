using System.Reflection;

namespace Finance.Modules.Receivables.Application;

public static class AssemblyReference
{
    public static Assembly Assembly => typeof(AssemblyReference).Assembly;
}

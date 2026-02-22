using System.Reflection;

namespace Finance.Modules.Receivables.Domain;

public static class AssemblyReference
{
    public static Assembly Assembly => typeof(AssemblyReference).Assembly;
}

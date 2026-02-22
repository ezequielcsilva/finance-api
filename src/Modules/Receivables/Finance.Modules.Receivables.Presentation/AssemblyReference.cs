using System.Reflection;

namespace Finance.Modules.Receivables.Presentation;

public static class AssemblyReference
{
    public static Assembly Assembly => typeof(AssemblyReference).Assembly;
}

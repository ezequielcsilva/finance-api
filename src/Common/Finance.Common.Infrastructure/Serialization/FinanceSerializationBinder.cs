using System.Reflection;
using Newtonsoft.Json.Serialization;

namespace Finance.Common.Infrastructure.Serialization;

/// <summary>
/// Custom serialization binder that supports type resolution when namespaces change.
/// If default resolution fails for Finance.* types, attempts to resolve by short type name
/// within the assembly to support outbox/inbox deserialization after vertical-slice refactoring.
/// </summary>
internal sealed class FinanceSerializationBinder : DefaultSerializationBinder
{
    public override Type BindToType(string? assemblyName, string typeName)
    {
        try
        {
            Type? type = base.BindToType(assemblyName, typeName);
            if (type is not null)
            {
                return type;
            }
        }
        catch
        {
            // Fall through to custom resolution for Finance types
        }

        if (string.IsNullOrEmpty(assemblyName) || string.IsNullOrEmpty(typeName))
        {
            throw new Newtonsoft.Json.JsonSerializationException($"Unable to bind type: assembly='{assemblyName}', type='{typeName}'");
        }

        if (!assemblyName.StartsWith("Finance.", StringComparison.OrdinalIgnoreCase))
        {
            throw new Newtonsoft.Json.JsonSerializationException($"Unable to bind type: assembly='{assemblyName}', type='{typeName}'");
        }

        string shortName = GetShortTypeName(typeName);
        if (string.IsNullOrEmpty(shortName))
        {
            throw new Newtonsoft.Json.JsonSerializationException($"Unable to resolve short type name from: {typeName}");
        }

        Assembly assembly;
        try
        {
            assembly = Assembly.Load(assemblyName);
        }
        catch (Exception ex)
        {
            throw new Newtonsoft.Json.JsonSerializationException($"Failed to load assembly '{assemblyName}' for type '{typeName}'", ex);
        }

        Type[] candidates = assembly.GetTypes()
            .Where(t => t.Name == shortName)
            .ToArray();

        if (candidates.Length == 1)
        {
            return candidates[0];
        }

        if (candidates.Length > 1)
        {
            throw new Newtonsoft.Json.JsonSerializationException(
                $"Ambiguous type '{shortName}' in assembly '{assemblyName}': found {candidates.Length} matches. " +
                $"Use full type name or ensure only one type with this name exists.");
        }

        throw new Newtonsoft.Json.JsonSerializationException(
            $"Type '{shortName}' not found in assembly '{assemblyName}'. Original type name: {typeName}");
    }

    private static string GetShortTypeName(string typeName)
    {
        int idx = typeName.LastIndexOf('.');
        if (idx >= 0 && idx < typeName.Length - 1)
        {
            string candidate = typeName[(idx + 1)..];
            int generic = candidate.IndexOf('`');
            if (generic > 0)
            {
                candidate = candidate[..generic];
            }
            return candidate;
        }
        return typeName;
    }
}

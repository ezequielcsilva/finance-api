using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Finance.Common.Infrastructure.Serialization;

/// <summary>
/// JsonSerializerSettings com TypeNameHandling.None para evitar CA2326.
/// O tipo é resolvido via coluna Type (AssemblyQualifiedName) no outbox.
/// </summary>
public static class SerializerSettings
{
    public static readonly JsonSerializerSettings Instance = new()
    {
        TypeNameHandling = TypeNameHandling.None,
        MetadataPropertyHandling = MetadataPropertyHandling.ReadAhead,
        MaxDepth = 64
    };
}

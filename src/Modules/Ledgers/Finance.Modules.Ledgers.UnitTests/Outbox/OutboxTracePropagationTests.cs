using System.Diagnostics;
using Finance.Common.Infrastructure.Outbox;
using FluentAssertions;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.Outbox;

/// <summary>
/// Testa a restauração de contexto W3C a partir de traceparent/tracestate.
/// </summary>
public sealed class OutboxTracePropagationTests
{
    [Fact]
    public void TryParseContext_WhenTraceParentValid_ReturnsContext()
    {
        const string traceParent = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01";
        string? traceState = null;

        ActivityContext? result = OutboxTracePropagation.TryParseContext(traceParent, traceState);

        result.Should().NotBeNull();
        result!.Value.TraceId.ToString().Should().Be("4bf92f3577b34da6a3ce929d0e0e4736");
        result.Value.SpanId.ToString().Should().Be("00f067aa0ba902b7");
    }

    [Fact]
    public void TryParseContext_WhenTraceParentNull_ReturnsNull()
    {
        ActivityContext? result = OutboxTracePropagation.TryParseContext(null, null);

        result.Should().BeNull();
    }

    [Fact]
    public void TryParseContext_WhenTraceParentEmpty_ReturnsNull()
    {
        ActivityContext? result = OutboxTracePropagation.TryParseContext("", null);

        result.Should().BeNull();
    }

    [Fact]
    public void TryParseContext_WhenTraceParentInvalid_ReturnsNull()
    {
        ActivityContext? result = OutboxTracePropagation.TryParseContext("invalid-trace-parent", null);

        result.Should().BeNull();
    }

    [Fact]
    public void TryParseContext_WhenTraceStateProvided_ParsesTraceParent()
    {
        const string traceParent = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-00";
        const string traceState = "vendor=value";

        ActivityContext? result = OutboxTracePropagation.TryParseContext(traceParent, traceState);

        result.Should().NotBeNull();
    }
}

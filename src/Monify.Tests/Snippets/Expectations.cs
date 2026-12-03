namespace Monify.Snippets;

using System.Diagnostics;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;

[DebuggerDisplay("{Minimum,nq} - {Maximum,nq}")]
public sealed record Expectations(string[] Declarations, Generated[] Generated, LanguageVersion Minimum, LanguageVersion Maximum)
{
    public void IsDeclaredIn(SolutionState state, bool supportsJsonSerialization = false)
    {
        foreach (string declaration in Declarations)
        {
            state.Sources.Add(declaration);
        }

        IEnumerable<Generated> sources = Generated.Where(source => !source.RequiresJsonSerialization || supportsJsonSerialization);

        string? prefix = Generated
            .FirstOrDefault(source => source.Hint.EndsWith(".JsonConverter", StringComparison.Ordinal))
            ?.Hint[..^".JsonConverter".Length];

        foreach (Generated generated in sources.OrderBy(source => GetGenerationOrder(source, prefix)))
        {
            generated.IsExpectedIn(state);
        }
    }

    private static int GetGenerationOrder(Generated source, string? prefix)
    {
        string hint = prefix is null ? source.Hint : source.Hint[(prefix.Length + 1)..];

        return hint switch
        {
            "DebuggerDisplay" => 0,
            "Equality.Self" => 1,
            "Equals" => 2,
            "IEquatable.Self" => 3,
            "IEquatable.Self.Equals" => 4,
            "GetHashCode" => 5,
            "Inequality.Self" => 6,
            "ToString" => 7,
            "ctor" => 8,
            "ConvertTo" => 9,
            "ConvertFrom" => 10,
            "Equality.Value" => 11,
            "IEquatable.Value" => 12,
            "IEquatable.Value.Equals" => 13,
            "Inequality.Value" => 14,
            "_value" => 15,
            _ when hint.StartsWith("Conversions.", StringComparison.Ordinal) => 16,
            _ when hint.StartsWith("Interfaces.", StringComparison.Ordinal) => 17,
            _ when hint.StartsWith("Methods.", StringComparison.Ordinal) => 18,
            _ when hint.StartsWith("Properties.", StringComparison.Ordinal) => 19,
            _ when hint.StartsWith("Binary.", StringComparison.Ordinal) => 20,
            _ when hint.StartsWith("Unary.", StringComparison.Ordinal) => 21,
            "JsonConverterFactory" => 22,
            "JsonConverter" => 23,
            _ => int.MaxValue,
        };
    }
}
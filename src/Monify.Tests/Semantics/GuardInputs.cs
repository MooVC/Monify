namespace Monify.Semantics;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

internal static class GuardInputs
{
    private static readonly SyntaxTree _tree = CSharpSyntaxTree.ParseText("class Sample { }");

    public static Compilation Compilation { get; } = CSharpCompilation.Create(
        "Sample",
        [_tree],
        [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)]);

    public static SemanticModel Model { get; } = Compilation.GetSemanticModel(_tree);

    public static INamedTypeSymbol Symbol { get; } = Compilation.GetSpecialType(SpecialType.System_Int32);
}
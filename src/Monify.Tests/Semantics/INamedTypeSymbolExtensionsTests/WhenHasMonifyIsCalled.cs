namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Monify.Semantics;

public sealed class WhenHasMonifyIsCalled
{
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public void GivenAttributeOnAnotherPartialDeclarationThenBooleanSettingsAreReadFromItsTree(bool enabled)
    {
        // Arrange
        string annotated = $$"""
            [Monify.Monify<int>(
                Passthrough = Settings.Disabled,
                DebuggerDisplay = Settings.Disabled,
                TypeConverter = Settings.{{(enabled ? "Enabled" : "Disabled")}})]
            public partial class Sample { }
            public static class Settings { public const bool Disabled = false; public const bool Enabled = true; }
            """;

        const string unannotated = "public partial class Sample { }";
        CSharpCompilation compilation = JsonCompilation.Create(annotated, unannotated);
        SemanticModel model = compilation.GetSemanticModel(compilation.SyntaxTrees.Last());

        INamedTypeSymbol subject = compilation
            .GetTypeByMetadataName("Sample")
            .ShouldNotBeNull();

        // Act
        bool result = subject.HasMonify(
            model,
            out ITypeSymbol value,
            out bool debuggerDisplay,
            out bool passthrough,
            out bool typeConverter);

        // Assert
        result.ShouldBeTrue();
        value.SpecialType.ShouldBe(SpecialType.System_Int32);
        debuggerDisplay.ShouldBeFalse();
        passthrough.ShouldBeFalse();
        typeConverter.ShouldBe(enabled);
    }
}
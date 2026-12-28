namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Monify.Semantics;

public sealed class WhenHasMonifyIsCalled
{
    [Test]
    public void GivenNullSubjectWhenReadingTypeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasMonify(null!, GuardInputs.Model, out _);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasMonify_Resources.HasMonifySubjectRequired);
    }

    [Test]
    public void GivenNullModelWhenReadingTypeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasMonify(GuardInputs.Symbol, null!, out _);

        // Act & Assert
        GuardAssertions.Null(act, "model", INamedTypeSymbolExtensions_HasMonify_Resources.HasMonifyModelRequired);
    }

    [Test]
    public void GivenNullSubjectWhenReadingPassthroughThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasMonify(null!, GuardInputs.Model, out _, out _);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasMonify_Resources.HasMonifySubjectRequired);
    }

    [Test]
    public void GivenNullModelWhenReadingPassthroughThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasMonify(GuardInputs.Symbol, null!, out _, out _);

        // Act & Assert
        GuardAssertions.Null(act, "model", INamedTypeSymbolExtensions_HasMonify_Resources.HasMonifyModelRequired);
    }

    [Test]
    public void GivenNullSubjectWhenReadingDebuggerDisplayThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasMonify(null!, GuardInputs.Model, out _, out _, out _);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasMonify_Resources.HasMonifySubjectRequired);
    }

    [Test]
    public void GivenNullModelWhenReadingDebuggerDisplayThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasMonify(GuardInputs.Symbol, null!, out _, out _, out _);

        // Act & Assert
        GuardAssertions.Null(act, "model", INamedTypeSymbolExtensions_HasMonify_Resources.HasMonifyModelRequired);
    }

    [Test]
    public void GivenNullSubjectWhenReadingTypeConverterThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasMonify(null!, GuardInputs.Model, out _, out _, out _, out _);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasMonify_Resources.HasMonifySubjectRequired);
    }

    [Test]
    public void GivenNullModelWhenReadingTypeConverterThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasMonify(GuardInputs.Symbol, null!, out _, out _, out _, out _);

        // Act & Assert
        GuardAssertions.Null(act, "model", INamedTypeSymbolExtensions_HasMonify_Resources.HasMonifyModelRequired);
    }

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
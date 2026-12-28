namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis.CSharp;
using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetPassthroughMethodsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughMethods(
            default!,
            GuardInputs.Compilation,
            [],
            [],
            LanguageVersion.Default,
            GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", GetPassthroughMethodsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughMethods(
            GuardInputs.Symbol,
            default!,
            [],
            [],
            LanguageVersion.Default,
            GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", GetPassthroughMethodsCompilationRequired);
    }

    [Test]
    public void GivenDefaultEquatablesThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughMethods(
            GuardInputs.Symbol,
            GuardInputs.Compilation,
            default,
            [],
            LanguageVersion.Default,
            GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Default(act, "equatables", GetPassthroughMethodsEquatablesRequired);
    }

    [Test]
    public void GivenDefaultInterfacesThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughMethods(
            GuardInputs.Symbol,
            GuardInputs.Compilation,
            [],
            default,
            LanguageVersion.Default,
            GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Default(act, "interfaces", GetPassthroughMethodsInterfacesRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughMethods(
            GuardInputs.Symbol,
            GuardInputs.Compilation,
            [],
            [],
            LanguageVersion.Default,
            default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetPassthroughMethodsSubjectRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis.CSharp;

public sealed class WhenGetPassthroughMethodsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughMethods(
            null!,
            GuardInputs.Compilation,
            [],
            [],
            LanguageVersion.Default,
            GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", INamedTypeSymbolExtensions_GetPassthroughMethods_Resources.GetPassthroughMethodsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughMethods(
            GuardInputs.Symbol,
            null!,
            [],
            [],
            LanguageVersion.Default,
            GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", INamedTypeSymbolExtensions_GetPassthroughMethods_Resources.GetPassthroughMethodsCompilationRequired);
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
        GuardAssertions.Default(act, "equatables", INamedTypeSymbolExtensions_GetPassthroughMethods_Resources.GetPassthroughMethodsEquatablesRequired);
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
        GuardAssertions.Default(act, "interfaces", INamedTypeSymbolExtensions_GetPassthroughMethods_Resources.GetPassthroughMethodsInterfacesRequired);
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
            null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_GetPassthroughMethods_Resources.GetPassthroughMethodsSubjectRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis.CSharp;

public sealed class WhenGetPassthroughPropertiesIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughProperties(null!, [], LanguageVersion.Default, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(
            act,
            "encapsulated",
            INamedTypeSymbolExtensions_GetPassthroughProperties_Resources.GetPassthroughPropertiesEncapsulatedRequired);
    }

    [Test]
    public void GivenDefaultInterfacesThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughProperties(
            GuardInputs.Symbol,
            default,
            LanguageVersion.Default,
            GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Default(
            act,
            "interfaces",
            INamedTypeSymbolExtensions_GetPassthroughProperties_Resources.GetPassthroughPropertiesInterfacesRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughProperties(GuardInputs.Symbol, [], LanguageVersion.Default, null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_GetPassthroughProperties_Resources.GetPassthroughPropertiesSubjectRequired);
    }
}
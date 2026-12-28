namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis.CSharp;
using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetPassthroughPropertiesIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughProperties(default!, [], LanguageVersion.Default, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(
            act,
            "encapsulated",
            GetPassthroughPropertiesEncapsulatedRequired);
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
            GetPassthroughPropertiesInterfacesRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetPassthroughProperties(GuardInputs.Symbol, [], LanguageVersion.Default, default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetPassthroughPropertiesSubjectRequired);
    }
}
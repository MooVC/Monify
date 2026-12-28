namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetConversionsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetConversions(null!, GuardInputs.Model, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", GetConversionsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullModelThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetConversions(GuardInputs.Symbol, null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "model", GetConversionsModelRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetConversions(GuardInputs.Symbol, GuardInputs.Model, null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetConversionsSubjectRequired);
    }
}
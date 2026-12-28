namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenGetConversionsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetConversions(null!, GuardInputs.Model, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", INamedTypeSymbolExtensions_GetConversions_Resources.GetConversionsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullModelThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetConversions(GuardInputs.Symbol, null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "model", INamedTypeSymbolExtensions_GetConversions_Resources.GetConversionsModelRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetConversions(GuardInputs.Symbol, GuardInputs.Model, null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_GetConversions_Resources.GetConversionsSubjectRequired);
    }
}
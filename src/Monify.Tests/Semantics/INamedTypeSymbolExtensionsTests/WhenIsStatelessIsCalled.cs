namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenIsStatelessIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsStateless(null!, GuardInputs.Symbol, out _);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_IsStateless_Resources.IsStatelessSubjectRequired);
    }

    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsStateless(GuardInputs.Symbol, null!, out _);

        // Act & Assert
        GuardAssertions.Null(act, "value", INamedTypeSymbolExtensions_IsStateless_Resources.IsStatelessValueRequired);
    }
}
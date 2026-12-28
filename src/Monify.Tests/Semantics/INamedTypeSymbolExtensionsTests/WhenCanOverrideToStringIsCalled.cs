namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenCanOverrideToStringIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.CanOverrideToString(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_CanOverrideToString_Resources.CanOverrideToStringSubjectRequired);
    }
}
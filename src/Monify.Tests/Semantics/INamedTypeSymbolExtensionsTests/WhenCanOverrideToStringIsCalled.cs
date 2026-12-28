namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenCanOverrideToStringIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.CanOverrideToString(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", CanOverrideToStringSubjectRequired);
    }
}
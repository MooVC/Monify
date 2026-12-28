namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenCanOverrideGetHashCodeIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.CanOverrideGetHashCode(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", CanOverrideGetHashCodeSubjectRequired);
    }
}
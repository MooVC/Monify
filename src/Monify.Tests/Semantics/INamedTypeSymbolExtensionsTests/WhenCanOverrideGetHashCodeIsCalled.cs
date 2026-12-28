namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenCanOverrideGetHashCodeIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.CanOverrideGetHashCode(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_CanOverrideGetHashCode_Resources.CanOverrideGetHashCodeSubjectRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenGetConstructorsIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetConstructors(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_GetConstructors_Resources.GetConstructorsSubjectRequired);
    }
}
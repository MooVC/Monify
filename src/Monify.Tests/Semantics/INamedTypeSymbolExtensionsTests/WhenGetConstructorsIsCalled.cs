namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetConstructorsIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetConstructors(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetConstructorsSubjectRequired);
    }
}
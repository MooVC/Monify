namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetDeclarationIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetDeclaration(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetDeclarationSubjectRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenGetDeclarationIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetDeclaration(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_GetDeclaration_Resources.GetDeclarationSubjectRequired);
    }
}
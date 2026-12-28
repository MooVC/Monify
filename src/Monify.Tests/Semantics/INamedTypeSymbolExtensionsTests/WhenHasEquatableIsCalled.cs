namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenHasEquatableIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasEquatable(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasEquatable_Resources.HasEquatableSubjectRequired);
    }
}
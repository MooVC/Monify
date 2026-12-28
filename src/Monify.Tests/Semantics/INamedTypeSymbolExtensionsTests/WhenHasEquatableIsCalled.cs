namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasEquatableIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasEquatable(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", HasEquatableSubjectRequired);
    }
}
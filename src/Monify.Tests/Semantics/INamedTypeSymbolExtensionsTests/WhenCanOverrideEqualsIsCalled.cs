namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenCanOverrideEqualsIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.CanOverrideEquals(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", CanOverrideEqualsSubjectRequired);
    }
}
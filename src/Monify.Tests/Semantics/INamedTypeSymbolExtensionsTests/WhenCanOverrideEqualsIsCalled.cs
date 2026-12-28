namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenCanOverrideEqualsIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.CanOverrideEquals(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_CanOverrideEquals_Resources.CanOverrideEqualsSubjectRequired);
    }
}
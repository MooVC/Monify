namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenHasEqualityOperatorIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasEqualityOperator(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasEqualityOperator_Resources.HasEqualityOperatorSubjectRequired);
    }
}
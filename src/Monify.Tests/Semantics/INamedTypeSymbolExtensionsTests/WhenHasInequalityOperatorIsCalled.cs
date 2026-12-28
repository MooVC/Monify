namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenHasInequalityOperatorIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasInequalityOperator(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasInequalityOperator_Resources.HasInequalityOperatorSubjectRequired);
    }
}
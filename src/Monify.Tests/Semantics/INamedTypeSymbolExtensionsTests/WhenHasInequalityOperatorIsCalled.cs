namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasInequalityOperatorIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasInequalityOperator(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", HasInequalityOperatorSubjectRequired);
    }
}
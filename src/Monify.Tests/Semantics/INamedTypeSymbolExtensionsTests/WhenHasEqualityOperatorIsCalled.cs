namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasEqualityOperatorIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasEqualityOperator(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", HasEqualityOperatorSubjectRequired);
    }
}
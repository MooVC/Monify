namespace Monify.Semantics.ISymbolExtensionsTests;

using static Monify.Semantics.ISymbolExtensions_Resources;

public sealed class WhenHasAttributeIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ISymbolExtensions.HasAttribute(default!, _ => true);

        // Act & Assert
        GuardAssertions.Null(act, "subject", HasAttributeSubjectRequired);
    }

    [Test]
    public void GivenNullPredicateThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ISymbolExtensions.HasAttribute(GuardInputs.Symbol, default!);

        // Act & Assert
        GuardAssertions.Null(act, "predicate", HasAttributePredicateRequired);
    }
}
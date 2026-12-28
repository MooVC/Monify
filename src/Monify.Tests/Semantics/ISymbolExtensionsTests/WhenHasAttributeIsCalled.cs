namespace Monify.Semantics.ISymbolExtensionsTests;

public sealed class WhenHasAttributeIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ISymbolExtensions.HasAttribute(null!, _ => true);

        // Act & Assert
        GuardAssertions.Null(act, "subject", ISymbolExtensions_HasAttribute_Resources.HasAttributeSubjectRequired);
    }

    [Test]
    public void GivenNullPredicateThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ISymbolExtensions.HasAttribute(GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "predicate", ISymbolExtensions_HasAttribute_Resources.HasAttributePredicateRequired);
    }
}
namespace Monify.Semantics.ISymbolExtensionsTests;

using static Monify.Semantics.ISymbolExtensions_Resources;

public sealed class WhenIsAttributeIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ISymbolExtensions.IsAttribute(default!, "Sample");

        // Act & Assert
        GuardAssertions.Null(act, "subject", IsAttributeSubjectRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => ISymbolExtensions.IsAttribute(GuardInputs.Symbol, text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", IsAttributeNameRequired);
    }
}
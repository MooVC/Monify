namespace Monify.Semantics.ISymbolExtensionsTests;

public sealed class WhenIsAttributeIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ISymbolExtensions.IsAttribute(null!, "Sample");

        // Act & Assert
        GuardAssertions.Null(act, "subject", ISymbolExtensions_IsAttribute_Resources.IsAttributeSubjectRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => ISymbolExtensions.IsAttribute(GuardInputs.Symbol, text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", ISymbolExtensions_IsAttribute_Resources.IsAttributeNameRequired);
    }
}
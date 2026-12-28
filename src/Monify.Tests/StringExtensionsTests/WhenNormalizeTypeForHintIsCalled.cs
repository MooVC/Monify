namespace Monify.StringExtensionsTests;

public sealed class WhenNormalizeTypeForHintIsCalled
{
    [Test]
    public void GivenInvalidValueThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => StringExtensions.NormalizeTypeForHint(text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "value", StringExtensions_NormalizeTypeForHint_Resources.NormalizeTypeForHintValueRequired);
    }
}
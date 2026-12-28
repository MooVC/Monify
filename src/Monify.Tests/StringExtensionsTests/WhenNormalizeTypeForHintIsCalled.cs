namespace Monify.StringExtensionsTests;

using static Monify.StringExtensions_Resources;

public sealed class WhenNormalizeTypeForHintIsCalled
{
    [Test]
    public void GivenInvalidValueThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => StringExtensions.NormalizeTypeForHint(text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "value", NormalizeTypeForHintValueRequired);
    }
}
namespace Monify.StringExtensionsTests;

public sealed class WhenNormalizeLineEndingsIsCalled
{
    [Test]
    public void GivenNullInputThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => StringExtensions.NormalizeLineEndings(null!);

        // Act & Assert
        GuardAssertions.Null(act, "input", StringExtensions_NormalizeLineEndings_Resources.NormalizeLineEndingsInputRequired);
    }
}
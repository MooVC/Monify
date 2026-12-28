namespace Monify.StringExtensionsTests;

using static Monify.StringExtensions_Resources;

public sealed class WhenNormalizeLineEndingsIsCalled
{
    [Test]
    public void GivenNullInputThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => StringExtensions.NormalizeLineEndings(default!);

        // Act & Assert
        GuardAssertions.Null(act, "input", NormalizeLineEndingsInputRequired);
    }
}
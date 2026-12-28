namespace Monify.AttributeAnalyzerTests;

using static Monify.AttributeAnalyzer_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenNullContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new AttributeAnalyzer().Initialize(null!);

        // Act & Assert
        GuardAssertions.Null(act, "context", InitializeContextRequired);
    }
}
namespace Monify.AttributeAnalyzerTests;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenNullContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new AttributeAnalyzer().Initialize(null!);

        // Act & Assert
        GuardAssertions.Null(act, "context", AttributeAnalyzer_Resources.InitializeContextRequired);
    }
}
namespace Monify.AttributeGeneratorTests;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenDefaultContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new AttributeGenerator().Initialize(default);

        // Act & Assert
        GuardAssertions.Default(act, "context", AttributeGenerator_Resources.InitializeContextRequired);
    }
}
namespace Monify.AttributeGeneratorTests;

using static Monify.AttributeGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenDefaultContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new AttributeGenerator().Initialize(default);

        // Act & Assert
        GuardAssertions.Default(act, "context", InitializeContextRequired);
    }
}
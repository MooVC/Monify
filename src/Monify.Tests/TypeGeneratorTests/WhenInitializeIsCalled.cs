namespace Monify.TypeGeneratorTests;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenDefaultContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new TypeGenerator().Initialize(default);

        // Act & Assert
        GuardAssertions.Default(act, "context", TypeGenerator_Resources.InitializeContextRequired);
    }
}
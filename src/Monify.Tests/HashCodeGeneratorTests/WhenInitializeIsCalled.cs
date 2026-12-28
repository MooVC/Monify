namespace Monify.HashCodeGeneratorTests;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenDefaultContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new HashCodeGenerator().Initialize(default);

        // Act & Assert
        GuardAssertions.Default(act, "context", HashCodeGenerator_Resources.InitializeContextRequired);
    }
}
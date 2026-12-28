namespace Monify.HashCodeGeneratorTests;

using static Monify.HashCodeGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenDefaultContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new HashCodeGenerator().Initialize(default);

        // Act & Assert
        GuardAssertions.Default(act, "context", InitializeContextRequired);
    }
}
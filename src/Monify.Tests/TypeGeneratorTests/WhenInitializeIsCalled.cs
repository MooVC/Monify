namespace Monify.TypeGeneratorTests;

using static Monify.TypeGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenDefaultContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new TypeGenerator().Initialize(default);

        // Act & Assert
        GuardAssertions.Default(act, "context", InitializeContextRequired);
    }
}
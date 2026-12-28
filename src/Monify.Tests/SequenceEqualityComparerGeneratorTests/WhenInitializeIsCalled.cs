namespace Monify.SequenceEqualityComparerGeneratorTests;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenDefaultContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new SequenceEqualityComparerGenerator().Initialize(default);

        // Act & Assert
        GuardAssertions.Default(act, "context", SequenceEqualityComparerGenerator_Resources.InitializeContextRequired);
    }
}
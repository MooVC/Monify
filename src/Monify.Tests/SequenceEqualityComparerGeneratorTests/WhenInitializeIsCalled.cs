namespace Monify.SequenceEqualityComparerGeneratorTests;

using static Monify.SequenceEqualityComparerGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenDefaultContextThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new SequenceEqualityComparerGenerator().Initialize(default);

        // Act & Assert
        GuardAssertions.Default(act, "context", InitializeContextRequired);
    }
}
namespace Monify.Semantics.ITypeSymbolExtensionsTests;

public sealed class WhenIsSequenceIsCalled
{
    [Test]
    public void GivenNullTypeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ITypeSymbolExtensions.IsSequence(null!);

        // Act & Assert
        GuardAssertions.Null(act, "type", ITypeSymbolExtensions_IsSequence_Resources.IsSequenceTypeRequired);
    }
}
namespace Monify.Semantics.ITypeSymbolExtensionsTests;

using static Monify.Semantics.ITypeSymbolExtensions_Resources;

public sealed class WhenIsSequenceIsCalled
{
    [Test]
    public void GivenNullTypeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ITypeSymbolExtensions.IsSequence(default!);

        // Act & Assert
        GuardAssertions.Null(act, "type", IsSequenceTypeRequired);
    }
}
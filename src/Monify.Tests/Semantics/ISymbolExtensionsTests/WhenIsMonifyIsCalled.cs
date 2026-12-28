namespace Monify.Semantics.ISymbolExtensionsTests;

public sealed class WhenIsMonifyIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ISymbolExtensions.IsMonify(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", ISymbolExtensions_IsMonify_Resources.IsMonifySubjectRequired);
    }
}
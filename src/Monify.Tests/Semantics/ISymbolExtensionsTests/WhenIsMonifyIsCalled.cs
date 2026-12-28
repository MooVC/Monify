namespace Monify.Semantics.ISymbolExtensionsTests;

using static Monify.Semantics.ISymbolExtensions_Resources;

public sealed class WhenIsMonifyIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ISymbolExtensions.IsMonify(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", IsMonifySubjectRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenIsSelfIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsSelf(default!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", IsSelfSubjectRequired);
    }

    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsSelf(GuardInputs.Symbol, default!);

        // Act & Assert
        GuardAssertions.Null(act, "value", IsSelfValueRequired);
    }
}
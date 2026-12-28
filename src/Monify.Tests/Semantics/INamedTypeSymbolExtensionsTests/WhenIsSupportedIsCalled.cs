namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenIsSupportedIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsSupported(null!, new());

        // Act & Assert
        GuardAssertions.Null(act, "subject", IsSupportedSubjectRequired);
    }

    [Test]
    public void GivenNullNestingThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsSupported(GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "nesting", IsSupportedNestingRequired);
    }
}
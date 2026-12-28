namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenIsSupportedIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsSupported(null!, new());

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_IsSupported_Resources.IsSupportedSubjectRequired);
    }

    [Test]
    public void GivenNullNestingThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsSupported(GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "nesting", INamedTypeSymbolExtensions_IsSupported_Resources.IsSupportedNestingRequired);
    }
}
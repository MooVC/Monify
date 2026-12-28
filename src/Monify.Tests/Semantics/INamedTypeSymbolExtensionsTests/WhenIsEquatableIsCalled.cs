namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenIsEquatableIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsEquatable(null!, GuardInputs.Compilation);

        // Act & Assert
        GuardAssertions.Null(act, "subject", IsEquatableSubjectRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsEquatable(GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", IsEquatableCompilationRequired);
    }
}
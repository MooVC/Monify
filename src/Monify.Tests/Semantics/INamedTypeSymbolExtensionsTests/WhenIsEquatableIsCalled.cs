namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenIsEquatableIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsEquatable(default!, GuardInputs.Compilation);

        // Act & Assert
        GuardAssertions.Null(act, "subject", IsEquatableSubjectRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsEquatable(GuardInputs.Symbol, default!);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", IsEquatableCompilationRequired);
    }
}
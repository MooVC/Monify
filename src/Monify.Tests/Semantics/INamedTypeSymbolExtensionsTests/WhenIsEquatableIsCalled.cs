namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenIsEquatableIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsEquatable(null!, GuardInputs.Compilation);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_IsEquatable_Resources.IsEquatableSubjectRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsEquatable(GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", INamedTypeSymbolExtensions_IsEquatable_Resources.IsEquatableCompilationRequired);
    }
}
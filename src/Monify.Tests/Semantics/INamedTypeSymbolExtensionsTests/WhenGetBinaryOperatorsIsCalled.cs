namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetBinaryOperatorsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetBinaryOperators(default!, GuardInputs.Compilation, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", GetBinaryOperatorsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetBinaryOperators(GuardInputs.Symbol, default!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", GetBinaryOperatorsCompilationRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetBinaryOperators(GuardInputs.Symbol, GuardInputs.Compilation, default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetBinaryOperatorsSubjectRequired);
    }
}
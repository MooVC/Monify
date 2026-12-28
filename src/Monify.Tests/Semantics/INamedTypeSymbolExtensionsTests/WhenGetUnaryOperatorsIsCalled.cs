namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetUnaryOperatorsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(default!, GuardInputs.Compilation, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", GetUnaryOperatorsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(GuardInputs.Symbol, default!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", GetUnaryOperatorsCompilationRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(GuardInputs.Symbol, GuardInputs.Compilation, default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetUnaryOperatorsSubjectRequired);
    }
}
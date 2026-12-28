namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetUnaryOperatorsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(null!, GuardInputs.Compilation, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", GetUnaryOperatorsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(GuardInputs.Symbol, null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", GetUnaryOperatorsCompilationRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(GuardInputs.Symbol, GuardInputs.Compilation, null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetUnaryOperatorsSubjectRequired);
    }
}
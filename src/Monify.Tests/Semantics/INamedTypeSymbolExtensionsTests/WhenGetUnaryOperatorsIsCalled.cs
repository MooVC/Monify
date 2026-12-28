namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenGetUnaryOperatorsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(null!, GuardInputs.Compilation, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", INamedTypeSymbolExtensions_GetUnaryOperators_Resources.GetUnaryOperatorsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(GuardInputs.Symbol, null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", INamedTypeSymbolExtensions_GetUnaryOperators_Resources.GetUnaryOperatorsCompilationRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetUnaryOperators(GuardInputs.Symbol, GuardInputs.Compilation, null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_GetUnaryOperators_Resources.GetUnaryOperatorsSubjectRequired);
    }
}
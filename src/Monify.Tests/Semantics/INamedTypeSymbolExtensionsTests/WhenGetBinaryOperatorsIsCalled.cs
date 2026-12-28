namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenGetBinaryOperatorsIsCalled
{
    [Test]
    public void GivenNullEncapsulatedThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetBinaryOperators(null!, GuardInputs.Compilation, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "encapsulated", INamedTypeSymbolExtensions_GetBinaryOperators_Resources.GetBinaryOperatorsEncapsulatedRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetBinaryOperators(GuardInputs.Symbol, null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", INamedTypeSymbolExtensions_GetBinaryOperators_Resources.GetBinaryOperatorsCompilationRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetBinaryOperators(GuardInputs.Symbol, GuardInputs.Compilation, null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_GetBinaryOperators_Resources.GetBinaryOperatorsSubjectRequired);
    }
}
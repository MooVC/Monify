namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenToTypeConversionIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToTypeConversion(null!, GuardInputs.Compilation, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_ToTypeConversion_Resources.ToTypeConversionSubjectRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToTypeConversion(GuardInputs.Symbol, null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", INamedTypeSymbolExtensions_ToTypeConversion_Resources.ToTypeConversionCompilationRequired);
    }

    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToTypeConversion(GuardInputs.Symbol, GuardInputs.Compilation, null!);

        // Act & Assert
        GuardAssertions.Null(act, "value", INamedTypeSymbolExtensions_ToTypeConversion_Resources.ToTypeConversionValueRequired);
    }
}
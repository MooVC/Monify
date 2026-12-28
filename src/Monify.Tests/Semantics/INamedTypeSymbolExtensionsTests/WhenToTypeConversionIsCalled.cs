namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenToTypeConversionIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToTypeConversion(null!, GuardInputs.Compilation, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", ToTypeConversionSubjectRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToTypeConversion(GuardInputs.Symbol, null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", ToTypeConversionCompilationRequired);
    }

    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToTypeConversion(GuardInputs.Symbol, GuardInputs.Compilation, null!);

        // Act & Assert
        GuardAssertions.Null(act, "value", ToTypeConversionValueRequired);
    }
}
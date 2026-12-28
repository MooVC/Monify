namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetInterfacesIsCalled
{
    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetInterfaces(default!, GuardInputs.Compilation, [], GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "value", GetInterfacesValueRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetInterfaces(GuardInputs.Symbol, default!, [], GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", GetInterfacesCompilationRequired);
    }

    [Test]
    public void GivenDefaultEquatablesThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetInterfaces(GuardInputs.Symbol, GuardInputs.Compilation, default, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Default(act, "equatables", GetInterfacesEquatablesRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetInterfaces(GuardInputs.Symbol, GuardInputs.Compilation, [], default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetInterfacesSubjectRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenGetInterfacesIsCalled
{
    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetInterfaces(null!, GuardInputs.Compilation, [], GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "value", INamedTypeSymbolExtensions_GetInterfaces_Resources.GetInterfacesValueRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetInterfaces(GuardInputs.Symbol, null!, [], GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", INamedTypeSymbolExtensions_GetInterfaces_Resources.GetInterfacesCompilationRequired);
    }

    [Test]
    public void GivenDefaultEquatablesThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetInterfaces(GuardInputs.Symbol, GuardInputs.Compilation, default, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Default(act, "equatables", INamedTypeSymbolExtensions_GetInterfaces_Resources.GetInterfacesEquatablesRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.GetInterfaces(GuardInputs.Symbol, GuardInputs.Compilation, [], null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_GetInterfaces_Resources.GetInterfacesSubjectRequired);
    }
}
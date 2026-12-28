namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenIsSelfIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsSelf(null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_IsSelf_Resources.IsSelfSubjectRequired);
    }

    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsSelf(GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "value", INamedTypeSymbolExtensions_IsSelf_Resources.IsSelfValueRequired);
    }
}
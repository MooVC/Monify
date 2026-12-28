namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;

public sealed class WhenInheritsSealedIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.InheritsSealed(null!, "Sample", SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_InheritsSealed_Resources.InheritsSealedSubjectRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.InheritsSealed(GuardInputs.Symbol, text, SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", INamedTypeSymbolExtensions_InheritsSealed_Resources.InheritsSealedNameRequired);
    }
}
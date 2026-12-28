namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenInheritsSealedIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.InheritsSealed(default!, "Sample", SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.Null(act, "subject", InheritsSealedSubjectRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.InheritsSealed(GuardInputs.Symbol, text, SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", InheritsSealedNameRequired);
    }
}
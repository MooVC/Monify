namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenCanOverrideIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.CanOverride(default!, "Sample", SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.Null(act, "subject", CanOverrideSubjectRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.CanOverride(GuardInputs.Symbol, text, SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", CanOverrideNameRequired);
    }
}
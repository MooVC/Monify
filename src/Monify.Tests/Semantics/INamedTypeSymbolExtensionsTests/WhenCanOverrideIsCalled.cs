namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;

public sealed class WhenCanOverrideIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.CanOverride(null!, "Sample", SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_CanOverride_Resources.CanOverrideSubjectRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.CanOverride(GuardInputs.Symbol, text, SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", INamedTypeSymbolExtensions_CanOverride_Resources.CanOverrideNameRequired);
    }
}
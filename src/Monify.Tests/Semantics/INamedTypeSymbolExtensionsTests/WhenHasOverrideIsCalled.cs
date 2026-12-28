namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;

public sealed class WhenHasOverrideIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasOverride(null!, "Sample", SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasOverride_Resources.HasOverrideSubjectRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.HasOverride(GuardInputs.Symbol, text, SpecialType.System_Int32);

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", INamedTypeSymbolExtensions_HasOverride_Resources.HasOverrideNameRequired);
    }
}
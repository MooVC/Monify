namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenToSerializationIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToSerialization(default!, GuardInputs.Compilation);

        // Act & Assert
        GuardAssertions.Null(act, "subject", ToSerializationSubjectRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToSerialization(GuardInputs.Symbol, default!);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", ToSerializationCompilationRequired);
    }
}
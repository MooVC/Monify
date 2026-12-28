namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenToSerializationIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToSerialization(null!, GuardInputs.Compilation);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_ToSerialization_Resources.ToSerializationSubjectRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.ToSerialization(GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", INamedTypeSymbolExtensions_ToSerialization_Resources.ToSerializationCompilationRequired);
    }
}
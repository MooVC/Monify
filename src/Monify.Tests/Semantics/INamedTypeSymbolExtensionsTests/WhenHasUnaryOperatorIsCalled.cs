namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenHasUnaryOperatorIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasUnaryOperator(null!, "op_UnaryNegation", GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasUnaryOperator_Resources.HasUnaryOperatorSubjectRequired);
    }

    [Test]
    public void GivenInvalidOperatorNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.HasUnaryOperator(GuardInputs.Symbol, text, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.RequiredText(act, "operatorName", INamedTypeSymbolExtensions_HasUnaryOperator_Resources.HasUnaryOperatorNameRequired);
    }

    [Test]
    public void GivenNullReturnTypeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasUnaryOperator(GuardInputs.Symbol, "op_UnaryNegation", null!);

        // Act & Assert
        GuardAssertions.Null(act, "returnType", INamedTypeSymbolExtensions_HasUnaryOperator_Resources.HasUnaryOperatorReturnTypeRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasUnaryOperatorIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasUnaryOperator(default!, "op_UnaryNegation", GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", HasUnaryOperatorSubjectRequired);
    }

    [Test]
    public void GivenInvalidOperatorNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.HasUnaryOperator(GuardInputs.Symbol, text, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.RequiredText(act, "operatorName", HasUnaryOperatorNameRequired);
    }

    [Test]
    public void GivenNullReturnTypeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasUnaryOperator(GuardInputs.Symbol, "op_UnaryNegation", default!);

        // Act & Assert
        GuardAssertions.Null(act, "returnType", HasUnaryOperatorReturnTypeRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

public sealed class WhenHasBinaryOperatorIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasBinaryOperator(null!, "op_Addition", GuardInputs.Symbol, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasBinaryOperator_Resources.HasBinaryOperatorSubjectRequired);
    }

    [Test]
    public void GivenInvalidOperatorNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.HasBinaryOperator(GuardInputs.Symbol, text, GuardInputs.Symbol, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.RequiredText(act, "operatorName", INamedTypeSymbolExtensions_HasBinaryOperator_Resources.HasBinaryOperatorNameRequired);
    }

    [Test]
    public void GivenNullLeftThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasBinaryOperator(GuardInputs.Symbol, "op_Addition", null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "left", INamedTypeSymbolExtensions_HasBinaryOperator_Resources.HasBinaryOperatorLeftRequired);
    }

    [Test]
    public void GivenNullRightThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasBinaryOperator(GuardInputs.Symbol, "op_Addition", GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "right", INamedTypeSymbolExtensions_HasBinaryOperator_Resources.HasBinaryOperatorRightRequired);
    }
}
namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasBinaryOperatorIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasBinaryOperator(null!, "op_Addition", GuardInputs.Symbol, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", HasBinaryOperatorSubjectRequired);
    }

    [Test]
    public void GivenInvalidOperatorNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.HasBinaryOperator(GuardInputs.Symbol, text, GuardInputs.Symbol, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.RequiredText(act, "operatorName", HasBinaryOperatorNameRequired);
    }

    [Test]
    public void GivenNullLeftThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasBinaryOperator(GuardInputs.Symbol, "op_Addition", null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "left", HasBinaryOperatorLeftRequired);
    }

    [Test]
    public void GivenNullRightThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasBinaryOperator(GuardInputs.Symbol, "op_Addition", GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "right", HasBinaryOperatorRightRequired);
    }
}
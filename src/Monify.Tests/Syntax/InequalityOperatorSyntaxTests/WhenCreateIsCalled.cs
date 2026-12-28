namespace Monify.Syntax.InequalityOperatorSyntaxTests;

using static Monify.Syntax.InequalityOperatorSyntax_Resources;

public sealed class WhenCreateIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => InequalityOperatorSyntax.Create(default!, "Sample", "int");

        // Act & Assert
        GuardAssertions.Null(act, "subject", CreateSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => InequalityOperatorSyntax.Create(TestSubject.Create(), text, "int");

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", CreateHintRequired);
    }

    [Test]
    public void GivenInvalidRightTypeThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => InequalityOperatorSyntax.Create(TestSubject.Create(), "Sample", text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "rightType", CreateRightTypeRequired);
    }
}
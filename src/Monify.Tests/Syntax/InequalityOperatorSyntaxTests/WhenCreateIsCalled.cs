namespace Monify.Syntax.InequalityOperatorSyntaxTests;

public sealed class WhenCreateIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => InequalityOperatorSyntax.Create(null!, "Sample", "int");

        // Act & Assert
        GuardAssertions.Null(act, "subject", InequalityOperatorSyntax_Resources.CreateSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => InequalityOperatorSyntax.Create(TestSubject.Create(), text, "int");

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", InequalityOperatorSyntax_Resources.CreateHintRequired);
    }

    [Test]
    public void GivenInvalidRightTypeThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => InequalityOperatorSyntax.Create(TestSubject.Create(), "Sample", text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "rightType", InequalityOperatorSyntax_Resources.CreateRightTypeRequired);
    }
}
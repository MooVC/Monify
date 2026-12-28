namespace Monify.Syntax.EqualityOperatorSyntaxTests;

public sealed class WhenCreateIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => EqualityOperatorSyntax.Create(null!, "Sample", "int");

        // Act & Assert
        GuardAssertions.Null(act, "subject", EqualityOperatorSyntax_Resources.CreateSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => EqualityOperatorSyntax.Create(TestSubject.Create(), text, "int");

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", EqualityOperatorSyntax_Resources.CreateHintRequired);
    }

    [Test]
    public void GivenInvalidRightTypeThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => EqualityOperatorSyntax.Create(TestSubject.Create(), "Sample", text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "rightType", EqualityOperatorSyntax_Resources.CreateRightTypeRequired);
    }
}
namespace Monify.Syntax.EqualityOperatorSyntaxTests;

using static Monify.Syntax.EqualityOperatorSyntax_Resources;

public sealed class WhenCreateIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => EqualityOperatorSyntax.Create(default!, "Sample", "int");

        // Act & Assert
        GuardAssertions.Null(act, "subject", CreateSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => EqualityOperatorSyntax.Create(TestSubject.Create(), text, "int");

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", CreateHintRequired);
    }

    [Test]
    public void GivenInvalidRightTypeThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => EqualityOperatorSyntax.Create(TestSubject.Create(), "Sample", text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "rightType", CreateRightTypeRequired);
    }
}
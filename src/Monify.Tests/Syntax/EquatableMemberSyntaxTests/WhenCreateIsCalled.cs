namespace Monify.Syntax.EquatableMemberSyntaxTests;

using static Monify.Syntax.EquatableMemberSyntax_Resources;

public sealed class WhenCreateIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => EquatableMemberSyntax.Create(default!, "int", "Sample", false, false, () => "true");

        // Act & Assert
        GuardAssertions.Null(act, "subject", CreateSubjectRequired);
    }

    [Test]
    public void GivenInvalidTypeThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => EquatableMemberSyntax.Create(TestSubject.Create(), text, "Sample", false, false, () => "true");

        // Act & Assert
        GuardAssertions.RequiredText(act, "type", CreateTypeRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => EquatableMemberSyntax.Create(TestSubject.Create(), "int", text, false, false, () => "true");

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", CreateNameRequired);
    }

    [Test]
    public void GivenNullImplementationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => EquatableMemberSyntax.Create(TestSubject.Create(), "int", "Sample", false, false, default!);

        // Act & Assert
        GuardAssertions.Null(act, "implementation", CreateImplementationRequired);
    }
}
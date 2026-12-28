namespace Monify.Syntax.EquatableMemberSyntaxTests;

public sealed class WhenCreateIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => EquatableMemberSyntax.Create(null!, "int", "Sample", false, false, () => "true");

        // Act & Assert
        GuardAssertions.Null(act, "subject", EquatableMemberSyntax_Resources.CreateSubjectRequired);
    }

    [Test]
    public void GivenInvalidTypeThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => EquatableMemberSyntax.Create(TestSubject.Create(), text, "Sample", false, false, () => "true");

        // Act & Assert
        GuardAssertions.RequiredText(act, "type", EquatableMemberSyntax_Resources.CreateTypeRequired);
    }

    [Test]
    public void GivenInvalidNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => EquatableMemberSyntax.Create(TestSubject.Create(), "int", text, false, false, () => "true");

        // Act & Assert
        GuardAssertions.RequiredText(act, "name", EquatableMemberSyntax_Resources.CreateNameRequired);
    }

    [Test]
    public void GivenNullImplementationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => EquatableMemberSyntax.Create(TestSubject.Create(), "int", "Sample", false, false, null!);

        // Act & Assert
        GuardAssertions.Null(act, "implementation", EquatableMemberSyntax_Resources.CreateImplementationRequired);
    }
}
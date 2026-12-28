namespace Monify.Syntax.PassthroughMemberSyntaxTests;

using Monify.Model;

public sealed class WhenCreateIsCalled
{
    [Test]
    public void GivenNullSubjectWhenRenderingPassthroughMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => PassthroughMemberSyntax.Create(null!, new PassthroughMethod());

        // Act & Assert
        GuardAssertions.Null(act, "subject", PassthroughMemberSyntax_Resources.CreateSubjectRequired);
    }

    [Test]
    public void GivenNullMethodWhenRenderingPassthroughMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => PassthroughMemberSyntax.Create(TestSubject.Create(), (PassthroughMethod)null!);

        // Act & Assert
        GuardAssertions.Null(act, "method", PassthroughMemberSyntax_Resources.CreateMethodRequired);
    }

    [Test]
    public void GivenNullSubjectWhenRenderingPassthroughPropertyThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => PassthroughMemberSyntax.Create(null!, new PassthroughProperty());

        // Act & Assert
        GuardAssertions.Null(act, "subject", PassthroughMemberSyntax_Resources.CreateSubjectRequired);
    }

    [Test]
    public void GivenNullPropertyWhenRenderingPassthroughPropertyThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => PassthroughMemberSyntax.Create(TestSubject.Create(), (PassthroughProperty)null!);

        // Act & Assert
        GuardAssertions.Null(act, "property", PassthroughMemberSyntax_Resources.CreatePropertyRequired);
    }
}
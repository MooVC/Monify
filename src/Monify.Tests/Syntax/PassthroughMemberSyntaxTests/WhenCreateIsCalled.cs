namespace Monify.Syntax.PassthroughMemberSyntaxTests;

using Monify.Model;
using static Monify.Syntax.PassthroughMemberSyntax_Resources;

public sealed class WhenCreateIsCalled
{
    [Test]
    public void GivenNullSubjectWhenRenderingPassthroughMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => PassthroughMemberSyntax.Create(null!, new PassthroughMethod());

        // Act & Assert
        GuardAssertions.Null(act, "subject", CreateSubjectRequired);
    }

    [Test]
    public void GivenNullMethodWhenRenderingPassthroughMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => PassthroughMemberSyntax.Create(TestSubject.Create(), (PassthroughMethod)null!);

        // Act & Assert
        GuardAssertions.Null(act, "method", CreateMethodRequired);
    }

    [Test]
    public void GivenNullSubjectWhenRenderingPassthroughPropertyThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => PassthroughMemberSyntax.Create(null!, new PassthroughProperty());

        // Act & Assert
        GuardAssertions.Null(act, "subject", CreateSubjectRequired);
    }

    [Test]
    public void GivenNullPropertyWhenRenderingPassthroughPropertyThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => PassthroughMemberSyntax.Create(TestSubject.Create(), (PassthroughProperty)null!);

        // Act & Assert
        GuardAssertions.Null(act, "property", CreatePropertyRequired);
    }
}
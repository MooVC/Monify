namespace Monify.Syntax.SubjectExtensionsTests;

using static Monify.Syntax.SubjectExtensions_Resources;

public sealed class WhenGetSelfTypeIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.GetSelfType(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", GetSelfTypeSubjectRequired);
    }
}
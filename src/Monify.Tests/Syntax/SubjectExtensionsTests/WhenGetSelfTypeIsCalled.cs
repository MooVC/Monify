namespace Monify.Syntax.SubjectExtensionsTests;

public sealed class WhenGetSelfTypeIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.GetSelfType(null!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", SubjectExtensions_ToSource_Resources.GetSelfTypeSubjectRequired);
    }
}
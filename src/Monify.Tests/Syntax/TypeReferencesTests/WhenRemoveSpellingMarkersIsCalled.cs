namespace Monify.Syntax.TypeReferencesTests;

public sealed class WhenRemoveSpellingMarkersIsCalled
{
    [Test]
    public void GivenNullCodeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => TypeReferences.RemoveSpellingMarkers(null!);

        // Act & Assert
        GuardAssertions.Null(act, "code", TypeReferences_Resources.RemoveSpellingMarkersCodeRequired);
    }
}
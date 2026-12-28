namespace Monify.Syntax.TypeReferencesTests;

using static Monify.Syntax.TypeReferences_Resources;

public sealed class WhenRemoveSpellingMarkersIsCalled
{
    [Test]
    public void GivenNullCodeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => TypeReferences.RemoveSpellingMarkers(null!);

        // Act & Assert
        GuardAssertions.Null(act, "code", RemoveSpellingMarkersCodeRequired);
    }
}
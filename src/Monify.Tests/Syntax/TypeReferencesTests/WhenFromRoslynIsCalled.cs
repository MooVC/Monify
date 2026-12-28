namespace Monify.Syntax.TypeReferencesTests;

public sealed class WhenFromRoslynIsCalled
{
    [Test]
    public void GivenInvalidSpellingThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => TypeReferences.FromRoslyn(text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "spelling", TypeReferences_Resources.FromRoslynSpellingRequired);
    }
}
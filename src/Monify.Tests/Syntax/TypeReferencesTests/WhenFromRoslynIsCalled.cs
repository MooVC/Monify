namespace Monify.Syntax.TypeReferencesTests;

using static Monify.Syntax.TypeReferences_Resources;

public sealed class WhenFromRoslynIsCalled
{
    [Test]
    public void GivenInvalidSpellingThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => TypeReferences.FromRoslyn(text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "spelling", FromRoslynSpellingRequired);
    }
}
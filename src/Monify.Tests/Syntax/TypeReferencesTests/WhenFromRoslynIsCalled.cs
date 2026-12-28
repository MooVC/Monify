namespace Monify.Syntax.TypeReferencesTests;

using static Monify.Syntax.TypeReferences_Resources;

public sealed class WhenFromRoslynIsCalled
{
    [Test]
    [Arguments("CustomerAttribute")]
    [Arguments("global::CustomerAttribute")]
    [Arguments("global::Demo.CustomerAttribute")]
    [Arguments("(int, global::Demo.CustomerAttribute)")]
    [Arguments("global::System.Collections.Generic.List<global::Demo.CustomerAttribute[]>")]
    public void GivenAnAttributeSuffixThenTheOriginalTypeSpellingIsPreserved(string spelling)
    {
        // Arrange & Act
        string actual = TypeReferences
            .FromRoslyn(spelling)
            .ToSnippet(Configuration.Options);

        // Assert
        actual.ShouldBe(spelling);
    }

    [Test]
    public void GivenInvalidSpellingThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => TypeReferences.FromRoslyn(text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "spelling", FromRoslynSpellingRequired);
    }
}
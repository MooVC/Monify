namespace Monify.SourceTests;

using MooVC.Syntax;
using static Monify.Source_Resources;

public sealed class WhenConstructed
{
    [Test]
    public void GivenNullCodeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => _ = new Source(default!, "Sample");

        // Act & Assert
        GuardAssertions.Null(act, "code", SourceCodeRequired);
    }

    [Test]
    public void GivenInvalidHintThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => _ = new Source(Snippet.Empty, text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", SourceHintRequired);
    }

    [Test]
    public void GivenAnAttributeSuffixFollowedByCommentTextThenTheLiteralIsPreserved()
    {
        // Arrange
        const string Code = "const string Label = \"Attribute/**/\";";

        // Act
        var source = new Source(Code, "Label");

        // Assert
        source.Code.ShouldBe(Code);
    }

    [Test]
    public void GivenCodeAndHintThenPropertiesAreSet()
    {
        // Arrange
        const string code = "code";
        const string hint = "hint";

        // Act
        var source = new Source(code, hint);

        // Assert
        source.Code.ShouldBe(code);
        source.Hint.ShouldBe(hint);
    }

    [Test]
    public void GivenCodeWithWindowsLineEndingsThenCodeIsNormalized()
    {
        // Arrange
        const string code = "line1\r\nline2\rline3";
        const string expected = "line1\nline2\nline3";
        const string hint = "hint";

        // Act
        var source = new Source(code, hint);

        // Assert
        source.Code.ShouldBe(expected);
    }
}
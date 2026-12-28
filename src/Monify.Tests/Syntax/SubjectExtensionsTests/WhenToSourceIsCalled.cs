namespace Monify.Syntax.SubjectExtensionsTests;

using MooVC.Syntax;
using MooVC.Syntax.CSharp;

public sealed class WhenToSourceIsCalled
{
    [Test]
    public void GivenNullSubjectWhenRenderingMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(null!, "Sample", Method.Undefined);

        // Act & Assert
        GuardAssertions.Null(act, "subject", SubjectExtensions_ToSource_Resources.ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintWhenRenderingMethodThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => SubjectExtensions.ToSource(TestSubject.Create(), text, Method.Undefined);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", SubjectExtensions_ToSource_Resources.ToSourceHintRequired);
    }

    [Test]
    public void GivenNullMemberWhenRenderingMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", (Method)null!);

        // Act & Assert
        GuardAssertions.Null(act, "member", SubjectExtensions_ToSource_Resources.ToSourceMemberRequired);
    }

    [Test]
    public void GivenNullAttributesWhenRenderingMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", Method.Undefined, null!);

        // Act & Assert
        GuardAssertions.Null(act, "attributes", SubjectExtensions_ToSource_Resources.ToSourceAttributesRequired);
    }

    [Test]
    public void GivenNullSubjectWhenRenderingComparisonThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(null!, "Sample", Comparison.Undefined);

        // Act & Assert
        GuardAssertions.Null(act, "subject", SubjectExtensions_ToSource_Resources.ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintWhenRenderingComparisonThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => SubjectExtensions.ToSource(TestSubject.Create(), text, Comparison.Undefined);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", SubjectExtensions_ToSource_Resources.ToSourceHintRequired);
    }

    [Test]
    public void GivenNullMemberWhenRenderingComparisonThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", (Comparison)null!);

        // Act & Assert
        GuardAssertions.Null(act, "member", SubjectExtensions_ToSource_Resources.ToSourceMemberRequired);
    }

    [Test]
    public void GivenNullSubjectWhenRenderingSnippetThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(null!, "Sample", Snippet.Empty);

        // Act & Assert
        GuardAssertions.Null(act, "subject", SubjectExtensions_ToSource_Resources.ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintWhenRenderingSnippetThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => SubjectExtensions.ToSource(TestSubject.Create(), text, Snippet.Empty);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", SubjectExtensions_ToSource_Resources.ToSourceHintRequired);
    }

    [Test]
    public void GivenNullMemberWhenRenderingSnippetThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", (Snippet)null!);

        // Act & Assert
        GuardAssertions.Null(act, "member", SubjectExtensions_ToSource_Resources.ToSourceMemberRequired);
    }

    [Test]
    public void GivenNullAttributesWhenRenderingSnippetThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", Snippet.Empty, null!);

        // Act & Assert
        GuardAssertions.Null(act, "attributes", SubjectExtensions_ToSource_Resources.ToSourceAttributesRequired);
    }

    [Test]
    public void GivenNullSubjectWhenRenderingSymbolThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(null!, "Sample", Symbol.Undefined);

        // Act & Assert
        GuardAssertions.Null(act, "subject", SubjectExtensions_ToSource_Resources.ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintWhenRenderingSymbolThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => SubjectExtensions.ToSource(TestSubject.Create(), text, Symbol.Undefined);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", SubjectExtensions_ToSource_Resources.ToSourceHintRequired);
    }

    [Test]
    public void GivenNullContractWhenRenderingSymbolThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", (Symbol)null!);

        // Act & Assert
        GuardAssertions.Null(act, "contract", SubjectExtensions_ToSource_Resources.ToSourceContractRequired);
    }

    [Test]
    public void GivenNullAttributesWhenRenderingSymbolThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", Symbol.Undefined, null!);

        // Act & Assert
        GuardAssertions.Null(act, "attributes", SubjectExtensions_ToSource_Resources.ToSourceAttributesRequired);
    }
}
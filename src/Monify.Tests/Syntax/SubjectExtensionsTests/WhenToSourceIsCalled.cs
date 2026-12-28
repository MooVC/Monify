namespace Monify.Syntax.SubjectExtensionsTests;

using MooVC.Syntax;
using MooVC.Syntax.CSharp;
using static Monify.Syntax.SubjectExtensions_Resources;

public sealed class WhenToSourceIsCalled
{
    [Test]
    public void GivenNullSubjectWhenRenderingMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(default!, "Sample", Method.Undefined);

        // Act & Assert
        GuardAssertions.Null(act, "subject", ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintWhenRenderingMethodThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => SubjectExtensions.ToSource(TestSubject.Create(), text, Method.Undefined);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", ToSourceHintRequired);
    }

    [Test]
    public void GivenNullMemberWhenRenderingMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", default(Method)!);

        // Act & Assert
        GuardAssertions.Null(act, "member", ToSourceMemberRequired);
    }

    [Test]
    public void GivenNullAttributesWhenRenderingMethodThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", Method.Undefined, default!);

        // Act & Assert
        GuardAssertions.Null(act, "attributes", ToSourceAttributesRequired);
    }

    [Test]
    public void GivenNullSubjectWhenRenderingComparisonThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(default!, "Sample", Comparison.Undefined);

        // Act & Assert
        GuardAssertions.Null(act, "subject", ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintWhenRenderingComparisonThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => SubjectExtensions.ToSource(TestSubject.Create(), text, Comparison.Undefined);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", ToSourceHintRequired);
    }

    [Test]
    public void GivenNullMemberWhenRenderingComparisonThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", default(Comparison)!);

        // Act & Assert
        GuardAssertions.Null(act, "member", ToSourceMemberRequired);
    }

    [Test]
    public void GivenNullSubjectWhenRenderingSnippetThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(default!, "Sample", Snippet.Empty);

        // Act & Assert
        GuardAssertions.Null(act, "subject", ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintWhenRenderingSnippetThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => SubjectExtensions.ToSource(TestSubject.Create(), text, Snippet.Empty);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", ToSourceHintRequired);
    }

    [Test]
    public void GivenNullMemberWhenRenderingSnippetThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", default(Snippet)!);

        // Act & Assert
        GuardAssertions.Null(act, "member", ToSourceMemberRequired);
    }

    [Test]
    public void GivenNullAttributesWhenRenderingSnippetThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", Snippet.Empty, default!);

        // Act & Assert
        GuardAssertions.Null(act, "attributes", ToSourceAttributesRequired);
    }

    [Test]
    public void GivenNullSubjectWhenRenderingSymbolThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(default!, "Sample", Symbol.Undefined);

        // Act & Assert
        GuardAssertions.Null(act, "subject", ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintWhenRenderingSymbolThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => SubjectExtensions.ToSource(TestSubject.Create(), text, Symbol.Undefined);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", ToSourceHintRequired);
    }

    [Test]
    public void GivenNullContractWhenRenderingSymbolThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", default(Symbol)!);

        // Act & Assert
        GuardAssertions.Null(act, "contract", ToSourceContractRequired);
    }

    [Test]
    public void GivenNullAttributesWhenRenderingSymbolThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => SubjectExtensions.ToSource(TestSubject.Create(), "Sample", Symbol.Undefined, default!);

        // Act & Assert
        GuardAssertions.Null(act, "attributes", ToSourceAttributesRequired);
    }
}
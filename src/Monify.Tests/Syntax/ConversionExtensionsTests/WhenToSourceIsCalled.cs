namespace Monify.Syntax.ConversionExtensionsTests;

using static Monify.Syntax.ConversionExtensions_Resources;
using Conversion = MooVC.Syntax.CSharp.Conversion;

public sealed class WhenToSourceIsCalled
{
    [Test]
    public void GivenNullConversionThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ConversionExtensions.ToSource(default!, TestSubject.Create(), "Sample");

        // Act & Assert
        GuardAssertions.Null(act, "conversion", ToSourceConversionRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ConversionExtensions.ToSource(Conversion.Undefined, default!, "Sample");

        // Act & Assert
        GuardAssertions.Null(act, "subject", ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => ConversionExtensions.ToSource(Conversion.Undefined, TestSubject.Create(), text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", ToSourceHintRequired);
    }
}
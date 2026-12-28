namespace Monify.Syntax.ConversionExtensionsTests;

using Conversion = MooVC.Syntax.CSharp.Conversion;

public sealed class WhenToSourceIsCalled
{
    [Test]
    public void GivenNullConversionThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ConversionExtensions.ToSource(null!, TestSubject.Create(), "Sample");

        // Act & Assert
        GuardAssertions.Null(act, "conversion", ConversionExtensions_ToSource_Resources.ToSourceConversionRequired);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ConversionExtensions.ToSource(Conversion.Undefined, null!, "Sample");

        // Act & Assert
        GuardAssertions.Null(act, "subject", ConversionExtensions_ToSource_Resources.ToSourceSubjectRequired);
    }

    [Test]
    public void GivenInvalidHintThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => ConversionExtensions.ToSource(Conversion.Undefined, TestSubject.Create(), text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "hint", ConversionExtensions_ToSource_Resources.ToSourceHintRequired);
    }
}
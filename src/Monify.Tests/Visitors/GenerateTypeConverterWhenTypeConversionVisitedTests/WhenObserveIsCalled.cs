namespace Monify.Visitors.GenerateTypeConverterWhenTypeConversionVisitedTests;

public sealed class WhenObserveIsCalled
{
    [Test]
    public void GivenNullInstanceThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new GenerateTypeConverterWhenTypeConversionVisited().Observe(null!);

        // Act & Assert
        GuardAssertions.Null(act, "instance", GenerateTypeConverterWhenTypeConversionVisited_Resources.ObserveInstanceRequired);
    }
}
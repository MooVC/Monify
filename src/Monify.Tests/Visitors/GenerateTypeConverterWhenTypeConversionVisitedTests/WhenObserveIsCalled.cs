namespace Monify.Visitors.GenerateTypeConverterWhenTypeConversionVisitedTests;

using static Monify.Visitors.GenerateTypeConverterWhenTypeConversionVisited_Resources;

public sealed class WhenObserveIsCalled
{
    [Test]
    public void GivenNullInstanceThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new GenerateTypeConverterWhenTypeConversionVisited().Observe(null!);

        // Act & Assert
        GuardAssertions.Null(act, "instance", ObserveInstanceRequired);
    }
}
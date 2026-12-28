namespace Monify.GenerationServicesTests;

using static Monify.GenerationServices_Resources;

public sealed class WhenGetServiceIsCalled
{
    [Test]
    public void GivenNullServiceTypeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new GenerationServices().GetService(default!);

        // Act & Assert
        GuardAssertions.Null(act, "serviceType", GetServiceServiceTypeRequired);
    }
}
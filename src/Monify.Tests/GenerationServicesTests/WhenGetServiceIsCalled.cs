namespace Monify.GenerationServicesTests;

public sealed class WhenGetServiceIsCalled
{
    [Test]
    public void GivenNullServiceTypeThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new GenerationServices().GetService(null!);

        // Act & Assert
        GuardAssertions.Null(act, "serviceType", GenerationServices_Resources.GetServiceServiceTypeRequired);
    }
}
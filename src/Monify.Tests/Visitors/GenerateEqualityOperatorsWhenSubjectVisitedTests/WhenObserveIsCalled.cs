namespace Monify.Visitors.GenerateEqualityOperatorsWhenSubjectVisitedTests;

using Monify.Model;
using static Monify.Visitors.GenerateEqualityOperatorsWhenSubjectVisited_Resources;

public sealed class WhenObserveIsCalled
{
    [Test]
    public void GivenNullInstanceThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => new GenerateEqualityOperatorsWhenSubjectVisited().Observe(default!);

        // Act & Assert
        GuardAssertions.Null(act, "instance", ObserveInstanceRequired);
    }

    [Test]
    public void GivenSubjectWithOperatorThenNoSourceIsGenerated()
    {
        // Arrange
        Subject subject = TestSubject.Create();
        subject.HasEqualityOperator = true;
        var visitor = new GenerateEqualityOperatorsWhenSubjectVisited();

        // Act
        IEnumerable<Source> sources = visitor.Observe(new Subject.Graph(subject));

        // Assert
        sources.ShouldBeEmpty();
    }

    [Test]
    public void GivenSubjectWithoutOperatorThenSelfIsGenerated()
    {
        // Arrange
        Subject subject = TestSubject.Create();
        var visitor = new GenerateEqualityOperatorsWhenSubjectVisited();

        // Act
        Source source = visitor
            .Observe(new Subject.Graph(subject))
            .Single();

        // Assert
        source.Hint.ShouldBe("Equality.Self");
    }
}
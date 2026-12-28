namespace Monify.Visitors
{
    using System.Collections.Generic;
    using Graphify;
    using Light.GuardClauses;
    using Monify.Model;
    using Monify.Syntax;

    using static Monify.Visitors.GenerateEqualityOperatorsWhenSubjectVisited_Resources;

    /// <summary>
    /// Generates the equality operator for two instances of the subject.
    /// </summary>
    internal sealed class GenerateEqualityOperatorsWhenSubjectVisited
        : ISubjectVisitor<Subject.Graph, Source>
    {
        /// <inheritdoc/>
        public IEnumerable<Source> Observe(Subject.Graph instance)
        {
            _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

            return Generate(instance);
        }

        private static IEnumerable<Source> Generate(Subject.Graph instance)
        {
            Subject subject = ((IGraph<Subject>)instance).Root;

            if (!subject.HasEqualityOperator)
            {
                yield return EqualityOperatorSyntax.Create(subject, "Equality.Self", subject.GetSelfType());
            }
        }
    }
}
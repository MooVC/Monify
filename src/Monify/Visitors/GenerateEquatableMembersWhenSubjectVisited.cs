namespace Monify.Visitors
{
    using System.Collections.Generic;
    using Graphify;
    using Light.GuardClauses;
    using Monify.Model;
    using Monify.Syntax;

    using static Monify.Syntax.EquatableMemberSyntax_Resources;
    using static Monify.Visitors.GenerateEquatableMembersWhenSubjectVisited_Resources;

    /// <summary>
    /// Generates equatable members for comparison with the subject type.
    /// </summary>
    internal sealed class GenerateEquatableMembersWhenSubjectVisited
        : ISubjectVisitor<Subject.Graph, Source>
    {
        /// <inheritdoc/>
        public IEnumerable<Source> Observe(Subject.Graph instance)
        {
            _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

            Subject subject = ((IGraph<Subject>)instance).Root;

            return EquatableMemberSyntax.Create(
                subject,
                subject.GetSelfType(),
                "Self",
                subject.IsEquatable,
                subject.HasEquatable,
                () => string.Format(SubjectEqualitySource, GenerateValueFieldWhenEncapsulatedVisited.Name));
        }
    }
}
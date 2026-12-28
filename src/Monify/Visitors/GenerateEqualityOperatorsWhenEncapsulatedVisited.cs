namespace Monify.Visitors
{
    using System.Collections.Generic;
    using Light.GuardClauses;
    using Monify.Model;
    using Monify.Syntax;

    using static Monify.Visitors.GenerateEqualityOperatorsWhenEncapsulatedVisited_Resources;

    /// <summary>
    /// Generates the equality operator between the subject and an encapsulated value.
    /// </summary>
    internal sealed class GenerateEqualityOperatorsWhenEncapsulatedVisited
        : ISubjectVisitor<Subject.Graph.EncapsulatedValues.Encapsulated, Source>
    {
        /// <inheritdoc/>
        public IEnumerable<Source> Observe(Subject.Graph.EncapsulatedValues.Encapsulated instance)
        {
            _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

            return Generate(instance);
        }

        private static IEnumerable<Source> Generate(Subject.Graph.EncapsulatedValues.Encapsulated instance)
        {
            Encapsulated encapsulated = instance._Value;

            if (encapsulated.HasEqualityOperator)
            {
                yield break;
            }

            string hint = instance._Index == Subject.IndexForEncapsulatedValue
                ? "Equality.Value"
                : $"Equality.Passthrough.Level{instance._Index:D2}";

            yield return EqualityOperatorSyntax.Create(instance._Root, hint, encapsulated.Type);
        }
    }
}
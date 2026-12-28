namespace Monify.Visitors
{
    using System.Collections.Generic;
    using Light.GuardClauses;
    using Monify.Model;
    using Monify.Syntax;

    using static Monify.Visitors.GenerateInequalityOperatorsWhenEncapsulatedVisited_Resources;

    /// <summary>
    /// Generates the inequality operator that compares the subject with an encapsulated value.
    /// </summary>
    internal sealed class GenerateInequalityOperatorsWhenEncapsulatedVisited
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

            if (encapsulated.HasInequalityOperator)
            {
                yield break;
            }

            string hint = instance._Index == Subject.IndexForEncapsulatedValue
                ? "Inequality.Value"
                : $"Inequality.Passthrough.Level{instance._Index:D2}";

            yield return InequalityOperatorSyntax.Create(instance._Root, hint, encapsulated.Type);
        }
    }
}
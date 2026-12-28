namespace Monify.Syntax
{
    using Light.GuardClauses;
    using Monify.Model;
    using MooVC.Syntax;
    using MooVC.Syntax.CSharp;

    using static Monify.Syntax.EqualityOperatorSyntax_Resources;

    internal static class EqualityOperatorSyntax
    {
        public static Source Create(Subject subject, string hint, string rightType)
        {
            _ = subject.MustNotBeNull(message: CreateSubjectRequired);
            _ = hint.MustNotBeNullOrWhiteSpace(message: CreateHintRequired);
            _ = rightType.MustNotBeNullOrWhiteSpace(message: CreateRightTypeRequired);

            Comparison comparison = Comparison.Undefined
                .WithOperator(Comparison.Types.Equality)
                .To(TypeReferences.FromRoslyn(rightType))
                .WithBody(Snippet.From(Configuration.Options, EqualitySource));

            return subject.ToSource(hint, comparison);
        }
    }
}
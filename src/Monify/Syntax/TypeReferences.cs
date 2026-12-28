namespace Monify.Syntax
{
    using Light.GuardClauses;
    using MooVC.Syntax.CSharp;

    using static Monify.Syntax.TypeReferences_Resources;

    internal static class TypeReferences
    {
        public static Symbol FromRoslyn(string spelling)
        {
            _ = spelling.MustNotBeNullOrWhiteSpace(message: FromRoslynSpellingRequired);

            // Preserve Roslyn's spelling for global namespace types, arrays, tuples and nested generics.
            return (Qualification)(Moniker)spelling;
        }
    }
}
namespace Monify.Semantics
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Monify.Semantics.INamedTypeSymbolExtensions_GetDeclaration_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> provided is supported by Monify.
        /// </summary>
        /// <param name="subject">
        /// The symbol for the type to be checked for Monify support.
        /// </param>
        /// <param name="isNesting">
        /// A value indicating whether the <paramref name="subject"/> represents the nesting type.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the type is annotated and partial, otherwise <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// When <paramref name="isNesting"/> is <see langword="true"/>, the <see langword="sealed"/> keyword will be omitted.
        /// </remarks>
        public static string GetDeclaration(this INamedTypeSymbol subject, bool isNesting = false)
        {
            _ = subject.MustNotBeNull(message: GetDeclarationSubjectRequired);

            string prefix = subject.IdentifyPrefix(isNesting);
            string type = subject.IdentifyType();

            return string
                .Join(" ", prefix, "partial", type)
                .TrimStart();
        }

        private static string IdentifyPrefix(this INamedTypeSymbol symbol, bool isNesting)
        {
            string @ref = symbol.IsRefLikeType
                ? "ref"
                : string.Empty;

            string @readonly = symbol.IsReadOnly
                ? "readonly"
                : string.Empty;

            string @sealed = symbol.TypeKind == TypeKind.Class && !isNesting
                ? "sealed"
                : string.Empty;

            return string
                .Join(" ", @readonly, @ref, @sealed)
                .Trim();
        }

        private static string IdentifyType(this INamedTypeSymbol symbol)
        {
            switch (symbol.TypeKind)
            {
                case TypeKind.Class:
                    return symbol.IsRecord ? "record" : "class";
                case TypeKind.Struct:
                    return symbol.IsRecord ? "record struct" : "struct";
                case TypeKind.Interface:
                    return "interface";
                default:
                    return string.Empty;
            }
        }
    }
}
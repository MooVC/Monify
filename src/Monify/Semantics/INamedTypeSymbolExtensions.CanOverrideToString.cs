namespace Monify.Semantics
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Monify.Semantics.INamedTypeSymbolExtensions_CanOverrideToString_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> can override <see cref="object.ToString()"/>.
        /// </summary>
        /// <param name="subject">
        /// The <paramref name="subject"/> to be checked.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="subject"/> can override <see cref="object.ToString()"/>, otherwise <see langword="false"/>.
        /// </returns>
        public static bool CanOverrideToString(this INamedTypeSymbol subject)
        {
            _ = subject.MustNotBeNull(message: CanOverrideToStringSubjectRequired);

            return subject.CanOverride(nameof(ToString), SpecialType.System_String);
        }
    }
}
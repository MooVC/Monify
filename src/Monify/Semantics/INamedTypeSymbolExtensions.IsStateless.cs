namespace Monify.Semantics
{
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Monify.Visitors;

    using static Monify.Semantics.INamedTypeSymbolExtensions_IsStateless_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        private const int ExpectedFieldsForStatelessType = 0;
        private const int ExpectedFieldsWhenFieldIsAlreadyDefined = 1;
        private const int OffsetForFieldWhenAlreadyDefined = 0;

        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> is stateless.
        /// </summary>
        /// <param name="subject">
        /// The subject for which the state holding capability is to be determined.
        /// </param>
        /// <param name="value">
        /// The type associated with the encapsulated value.
        /// </param>
        /// <param name="hasFieldForEncapsulatedValue">
        /// <see langword="true"/> if the <paramref name="subject"/> already defines a field for the encapsulated value, otherwise <see langword="false"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="subject"/> is stateless, otherwise <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// If the class holds state, then it points to a design issue, as the class is intended to represent a single state.
        /// </remarks>
        public static bool IsStateless(this INamedTypeSymbol subject, ITypeSymbol value, out bool hasFieldForEncapsulatedValue)
        {
            _ = subject.MustNotBeNull(message: IsStatelessSubjectRequired);
            _ = value.MustNotBeNull(message: IsStatelessValueRequired);

            IFieldSymbol[] fields = subject
                .GetMembers()
                .Where(member => member.Kind == SymbolKind.Field && !member.IsStatic)
                .OfType<IFieldSymbol>()
                .Where(field => !field.IsImplicitlyDeclared || IsExplicitlyDeclaredBackingField(field))
                .ToArray();

            hasFieldForEncapsulatedValue = fields.Any(field => field.Name.Equals(GenerateValueFieldWhenEncapsulatedVisited.Name)
                && SymbolEqualityComparer.IncludeNullability.Equals(field.Type, value));

            if (fields.Length == ExpectedFieldsForStatelessType)
            {
                return true;
            }

            if (fields.Length == ExpectedFieldsWhenFieldIsAlreadyDefined)
            {
                IFieldSymbol field = fields[OffsetForFieldWhenAlreadyDefined];

                hasFieldForEncapsulatedValue = field.Name.Equals(GenerateValueFieldWhenEncapsulatedVisited.Name)
                    && SymbolEqualityComparer.IncludeNullability.Equals(field.Type, value);
            }

            return hasFieldForEncapsulatedValue;
        }

        private static bool IsExplicitlyDeclaredBackingField(IFieldSymbol field)
        {
            return field.AssociatedSymbol is IPropertySymbol property && !property.IsImplicitlyDeclared;
        }
    }
}
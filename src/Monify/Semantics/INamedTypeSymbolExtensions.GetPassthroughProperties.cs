namespace Monify.Semantics
{
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Monify.Model;

    using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;
    using LanguageVersion = Microsoft.CodeAnalysis.CSharp.LanguageVersion;

    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Identifies the properties declared by the <paramref name="encapsulated"/> type that should be forwarded.
        /// </summary>
        /// <param name="encapsulated">
        /// The encapsulated type whose properties are to be inspected.
        /// </param>
        /// <param name="interfaces">
        /// The interfaces that will be forwarded.
        /// </param>
        /// <param name="languageVersion">
        /// The language version used by the subject type.
        /// </param>
        /// <param name="subject">
        /// The subject type being generated.
        /// </param>
        /// <returns>
        /// The properties that should be forwarded to the encapsulated value.
        /// </returns>
        public static ImmutableArray<PassthroughProperty> GetPassthroughProperties(
            this INamedTypeSymbol encapsulated,
            ImmutableArray<string> interfaces,
            LanguageVersion languageVersion,
            INamedTypeSymbol subject)
        {
            _ = encapsulated.MustNotBeNull(message: GetPassthroughPropertiesEncapsulatedRequired);
            _ = interfaces.MustNotBeDefault(message: GetPassthroughPropertiesInterfacesRequired);
            _ = subject.MustNotBeNull(message: GetPassthroughPropertiesSubjectRequired);

            return encapsulated
                .GetMembers()
                .OfType<IPropertySymbol>()
                .Where(property => property.IsPassthroughPropertyCandidate(encapsulated, subject, interfaces, languageVersion))
                .Where(property => !subject.HasPassthroughProperty(property))
                .Select(property => property.CreatePassthroughProperty(encapsulated, subject))
                .OrderBy(property => property.ExplicitInterface)
                .ThenBy(property => property.Name)
                .ThenBy(property => string.Join(",", property.Parameters.Select(parameter => parameter.Type)))
                .ToImmutableArray();
        }

        private static PassthroughProperty CreatePassthroughProperty(this IPropertySymbol property, INamedTypeSymbol encapsulated, INamedTypeSymbol subject)
        {
            IPropertySymbol explicitImplementation = property.ExplicitInterfaceImplementations.FirstOrDefault();
            IPropertySymbol declaration = explicitImplementation ?? property;
            string accessibility = string.Empty;
            string explicitInterface = string.Empty;
            string getterAccessibility = string.Empty;
            bool hasGetter;
            bool hasSetter;
            string setterAccessibility = string.Empty;

            if (explicitImplementation is null)
            {
                accessibility = property.DeclaredAccessibility.ToSource();
                getterAccessibility = GetAccessorAccessibility(property, property.GetMethod, encapsulated, subject);
                hasGetter = property.GetMethod?.DeclaredAccessibility.CanForward(encapsulated, subject) is true;
                hasSetter = property.SetMethod?.DeclaredAccessibility.CanForward(encapsulated, subject) is true;
                setterAccessibility = GetAccessorAccessibility(property, property.SetMethod, encapsulated, subject);
            }
            else
            {
                explicitInterface = explicitImplementation.ContainingType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                hasGetter = declaration.GetMethod is object;
                hasSetter = declaration.SetMethod is object;
            }

            return new PassthroughProperty()
                .WithAccessibility(accessibility)
                .WithExplicitInterface(explicitInterface)
                .WithGetterAccessibility(getterAccessibility)
                .HasGetter(hasGetter)
                .HasSetter(hasSetter)
                .IsIndexer(declaration.IsIndexer)
                .WithName(declaration.Name)
                .WithParameters(declaration.Parameters
                    .Select(CreatePassthroughParameter)
                    .ToArray())
                .WithSetterAccessibility(setterAccessibility)
                .WithType(declaration.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));
        }

        private static string GetAccessorAccessibility(
            IPropertySymbol property,
            IMethodSymbol accessor,
            INamedTypeSymbol encapsulated,
            INamedTypeSymbol subject)
        {
            bool omitAccessibility = accessor is null
                || !accessor.DeclaredAccessibility.CanForward(encapsulated, subject)
                || accessor.DeclaredAccessibility == property.DeclaredAccessibility;

            if (omitAccessibility)
            {
                return string.Empty;
            }

            return accessor.DeclaredAccessibility.ToSource();
        }

        private static bool HasPassthroughProperty(this INamedTypeSymbol subject, IPropertySymbol property)
        {
            IPropertySymbol explicitImplementation = property.ExplicitInterfaceImplementations.FirstOrDefault();

            IEnumerable<IPropertySymbol> candidates = subject
                .GetMembers()
                .OfType<IPropertySymbol>();

            foreach (IPropertySymbol candidate in candidates)
            {
                bool implementsInterfaceProperty = explicitImplementation is object
                    && candidate.ExplicitInterfaceImplementations.Any(implementation => SymbolEqualityComparer.Default.Equals(implementation, explicitImplementation));

                if (implementsInterfaceProperty)
                {
                    return true;
                }

                bool matchesSignature = explicitImplementation is null
                    && candidate.Name == property.Name
                    && candidate.Parameters.Length == property.Parameters.Length
                    && candidate.Parameters
                        .Zip(property.Parameters, IsEquivalentParameter)
                        .All(isEquivalent => isEquivalent);

                if (matchesSignature)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsPassthroughPropertyCandidate(
            this IPropertySymbol property,
            INamedTypeSymbol encapsulated,
            INamedTypeSymbol subject,
            ImmutableArray<string> interfaces,
            LanguageVersion languageVersion)
        {
            bool isUnsupportedProperty = property.IsStatic
                || property.ReturnsByRef
                || property.ReturnsByRefReadonly
                || !property.HasSourceCompatibleSignature(languageVersion);

            if (isUnsupportedProperty)
            {
                return false;
            }

            if (property.ExplicitInterfaceImplementations.Length > 0)
            {
                return property.ExplicitInterfaceImplementations.Any(implementation => implementation.CanForwardExplicitImplementation(encapsulated, subject, interfaces));
            }

            bool canForwardGetter = property.GetMethod?.DeclaredAccessibility.CanForward(encapsulated, subject) is true;
            bool canForwardSetter = property.SetMethod?.DeclaredAccessibility.CanForward(encapsulated, subject) is true;

            return property.DeclaredAccessibility.CanForward(encapsulated, subject)
                && (canForwardGetter || canForwardSetter);
        }

        private static bool CanForwardExplicitImplementation(
            this IPropertySymbol implementation,
            INamedTypeSymbol encapsulated,
            INamedTypeSymbol subject,
            ImmutableArray<string> interfaces)
        {
            string @interface = implementation.ContainingType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            return implementation.ContainingType.DeclaredAccessibility.CanForward(encapsulated, subject)
                && interfaces.Contains(@interface);
        }
    }
}
namespace Monify.Semantics
{
    using System;
    using System.Collections.Immutable;
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Monify.Model;

    using static Monify.Semantics.INamedTypeSymbolExtensions_GetConversions_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Identifies the implicit and explicit conversion operators declared by the <paramref name="encapsulated"/> type.
        /// </summary>
        /// <param name="encapsulated">The encapsulated type whose operators are to be inspected.</param>
        /// <param name="subject">The subject type being generated.</param>
        /// <returns>The conversions that should be forwarded to the subject.</returns>
        public static ImmutableArray<Conversion> GetConversions(this INamedTypeSymbol encapsulated, SemanticModel model, INamedTypeSymbol subject)
        {
            _ = encapsulated.MustNotBeNull(message: GetConversionsEncapsulatedRequired);
            _ = model.MustNotBeNull(message: GetConversionsModelRequired);
            _ = subject.MustNotBeNull(message: GetConversionsSubjectRequired);

            ImmutableArray<Conversion>.Builder conversions = ImmutableArray.CreateBuilder<Conversion>();

            foreach (IMethodSymbol method in encapsulated.GetMembers().OfType<IMethodSymbol>())
            {
                if (!(method.IsOperator() && method.IsConversion()))
                {
                    continue;
                }

                bool isParameterEncapsulated = method.Parameters[0].Type.Equals(encapsulated, SymbolEqualityComparer.IncludeNullability);
                bool isReturnEncapsulated = method.ReturnType.Equals(encapsulated, SymbolEqualityComparer.IncludeNullability);

                if (!isParameterEncapsulated && !isReturnEncapsulated)
                {
                    continue;
                }

                ITypeSymbol parameter = isParameterEncapsulated ? subject : method.Parameters[0].Type;
                ITypeSymbol result = isReturnEncapsulated ? subject : method.ReturnType;

                if (parameter.Equals(result, SymbolEqualityComparer.Default)
                 || subject.HasConversion(parameter, result, method.Name)
                 || IsDuplicateOfMonifyConversions(encapsulated, model, method, isParameterEncapsulated, isReturnEncapsulated))
                {
                    continue;
                }

                conversions.Add(new Conversion()
                    .IsParameterSubject(isParameterEncapsulated)
                    .IsReturnSubject(isReturnEncapsulated)
                    .WithOperator(method.Name)
                    .WithParameter(parameter.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))
                    .WithReturn(result.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));
            }

            return conversions
                .OrderBy(conversion => conversion.Operator)
                .ThenBy(conversion => conversion.Parameter)
                .ThenBy(conversion => conversion.Return)
                .ToImmutableArray();
        }

        private static bool IsConversion(this IMethodSymbol method)
        {
            bool isOperator = method.MethodKind == MethodKind.Conversion || method.MethodKind == MethodKind.BuiltinOperator;
            bool hasExpectedParameters = method.Parameters.Length == ExpectedParametersForConversion;

            return isOperator && hasExpectedParameters;
        }

        private static bool IsDuplicateOfMonifyConversions(
            INamedTypeSymbol encapsulated,
            SemanticModel model,
            IMethodSymbol method,
            bool isParameterEncapsulated,
            bool isReturnEncapsulated)
        {
            return encapsulated.HasMonify(model, out ITypeSymbol inner)
                && ((isReturnEncapsulated && method.Parameters[0].Type.Equals(inner, SymbolEqualityComparer.IncludeNullability))
                 || (isParameterEncapsulated && method.ReturnType.Equals(inner, SymbolEqualityComparer.IncludeNullability)));
        }

        private static bool IsOperator(this IMethodSymbol method)
        {
            return method.Name.Equals(ImplicitOperatorName, StringComparison.Ordinal)
                || method.Name.Equals(ExplicitOperatorName, StringComparison.Ordinal);
        }
    }
}
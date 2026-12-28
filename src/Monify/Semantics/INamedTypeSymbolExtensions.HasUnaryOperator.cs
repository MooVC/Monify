namespace Monify.Semantics
{
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Monify.Semantics.INamedTypeSymbolExtensions_HasUnaryOperator_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> declares its own unary operator.
        /// </summary>
        /// <param name="subject">
        /// The <paramref name="subject"/> to be checked.
        /// </param>
        /// <param name="operatorName">
        /// The name of the operator to check.
        /// </param>
        /// <param name="returnType">
        /// The return type associated with the operator.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="subject"/> declares the operator, otherwise <see langword="false"/>.
        /// </returns>
        public static bool HasUnaryOperator(this INamedTypeSymbol subject, string operatorName, ITypeSymbol returnType)
        {
            _ = subject.MustNotBeNull(message: HasUnaryOperatorSubjectRequired);
            _ = operatorName.MustNotBeNullOrWhiteSpace(message: HasUnaryOperatorNameRequired);
            _ = returnType.MustNotBeNull(message: HasUnaryOperatorReturnTypeRequired);

            return subject
                .GetMembers()
                .OfType<IMethodSymbol>()
                .Any(method => method.IsUnaryOperator(operatorName, returnType));
        }

        private static bool IsUnaryOperator(this IMethodSymbol method, string operatorName, ITypeSymbol returnType)
        {
            return (method.MethodKind == MethodKind.UserDefinedOperator || method.MethodKind == MethodKind.BuiltinOperator)
                && method.Name == operatorName
                && method.Parameters.Length == ExpectedParametersForUnaryOperator
                && method.Parameters[0].Type.Equals(method.ContainingType, SymbolEqualityComparer.IncludeNullability)
                && method.ReturnType.Equals(returnType, SymbolEqualityComparer.IncludeNullability);
        }
    }
}
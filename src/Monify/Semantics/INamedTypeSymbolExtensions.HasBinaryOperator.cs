namespace Monify.Semantics
{
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Monify.Semantics.INamedTypeSymbolExtensions_HasBinaryOperator_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        private const int OffsetForLeftOperand = 0;
        private const int OffsetForRightOperand = 1;

        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> declares its own binary operator named <paramref name="operatorName"/>.
        /// </summary>
        /// <param name="subject">The <paramref name="subject"/> to be checked.</param>
        /// <param name="operatorName">The name of the operator to check.</param>
        /// <param name="left">The type of the left operand.</param>
        /// <param name="right">The type of the right operand.</param>
        /// <returns><see langword="true"/> if the <paramref name="subject"/> declares the operator, otherwise <see langword="false"/>.</returns>
        public static bool HasBinaryOperator(this INamedTypeSymbol subject, string operatorName, ITypeSymbol left, ITypeSymbol right)
        {
            _ = subject.MustNotBeNull(message: HasBinaryOperatorSubjectRequired);
            _ = operatorName.MustNotBeNullOrWhiteSpace(message: HasBinaryOperatorNameRequired);
            _ = left.MustNotBeNull(message: HasBinaryOperatorLeftRequired);
            _ = right.MustNotBeNull(message: HasBinaryOperatorRightRequired);

            return subject
                .GetMembers()
                .OfType<IMethodSymbol>()
                .Any(method => method.IsBinaryOperator(operatorName, left, right));
        }

        private static bool IsBinaryOperator(this IMethodSymbol method, string operatorName, ITypeSymbol left, ITypeSymbol right)
        {
            return (method.MethodKind == MethodKind.UserDefinedOperator || method.MethodKind == MethodKind.BuiltinOperator)
                && method.Name == operatorName
                && method.Parameters.Length == ExpectedParametersForOperator
                && method.Parameters[OffsetForLeftOperand].Type.Equals(left, SymbolEqualityComparer.IncludeNullability)
                && method.Parameters[OffsetForRightOperand].Type.Equals(right, SymbolEqualityComparer.IncludeNullability);
        }
    }
}
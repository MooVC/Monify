namespace Monify.Semantics
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp.Syntax;
    using Monify.Model;
    using Monify.Syntax;

    using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> provided is supported by Monify.
        /// </summary>
        /// <param name="subject">
        /// The symbol for the type to be checked for Monify support.
        /// </param>
        /// <param name="nesting">
        /// The stack that receives the declarations of the types containing <paramref name="subject"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the type is annotated and partial, otherwise <see langword="false"/>.
        /// </returns>
        public static bool IsSupported(this INamedTypeSymbol subject, Stack<Nesting> nesting)
        {
            _ = subject.MustNotBeNull(message: IsSupportedSubjectRequired);
            _ = nesting.MustNotBeNull(message: IsSupportedNestingRequired);

            INamedTypeSymbol current = subject;

            do
            {
                current = current.ContainingType;

                if (current is null)
                {
                    return true;
                }

                bool isPartial = current.DeclaringSyntaxReferences
                    .OfType<TypeDeclarationSyntax>()
                    .All(type => type.IsPartial());

                if (!isPartial)
                {
                    return false;
                }

                string declaration = current.GetDeclaration(isNesting: true);

                if (declaration is null)
                {
                    return false;
                }

                Nesting parent = new Nesting()
                    .WithDeclaration(declaration)
                    .WithName(current.Name)
                    .WithQualification(current.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat));

                nesting.Push(parent);
            }
            while (true);
        }
    }
}
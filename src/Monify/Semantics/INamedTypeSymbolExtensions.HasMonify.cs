namespace Monify.Semantics
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp.Syntax;

    using static Monify.Semantics.INamedTypeSymbolExtensions_HasMonify_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="ISymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        private const string DebuggerDisplayArgumentName = "DebuggerDisplay";
        private const string EncapsulatedValueTypeArgumentName = "Type";
        private const int ExpectedGenericArgumentCountForMonifyAttribute = 1;
        private const int OffsetForEncapsulatedTypeOnMonifyAttribute = 0;
        private const string PassthroughArgumentName = "Passthrough";
        private const string TypeConverterArgumentName = "TypeConverter";

        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> provided is annotated with the Monify attribute.
        /// </summary>
        /// <param name="subject">
        /// The symbol to be checked for the presence of the Monify attribute.
        /// </param>
        /// <param name="model">
        /// Allows asking semantic questions about a tree of syntax nodes in a Compilation.
        /// </param>
        /// <param name="value">
        /// The type of the value to be encapsulated by the <paramref name="subject"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the Monify attribute is present on the <paramref name="subject"/>, otherwise <see langword="false"/>.
        /// </returns>
        public static bool HasMonify(this INamedTypeSymbol subject, SemanticModel model, out ITypeSymbol value)
        {
            return subject.HasMonify(model, out value, out _, out _);
        }

        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> provided is annotated with the Monify attribute.
        /// </summary>
        /// <param name="subject">
        /// The symbol to be checked for the presence of the Monify attribute.
        /// </param>
        /// <param name="model">
        /// Allows asking semantic questions about a tree of syntax nodes in a Compilation.
        /// </param>
        /// <param name="value">
        /// The type of the value to be encapsulated by the <paramref name="subject"/>.
        /// </param>
        /// <param name="passthrough">
        /// A value indicating whether passthrough interfaces, methods and properties should be generated.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the Monify attribute is present on the <paramref name="subject"/>, otherwise <see langword="false"/>.
        /// </returns>
        public static bool HasMonify(this INamedTypeSymbol subject, SemanticModel model, out ITypeSymbol value, out bool passthrough)
        {
            return subject.HasMonify(model, out value, out _, out passthrough);
        }

        /// <summary>
        /// Determines whether or not the <paramref name="subject"/> provided is annotated with the Monify attribute.
        /// </summary>
        /// <param name="subject">
        /// The symbol to be checked for the presence of the Monify attribute.
        /// </param>
        /// <param name="model">
        /// Allows asking semantic questions about a tree of syntax nodes in a Compilation.
        /// </param>
        /// <param name="value">
        /// The type of the value to be encapsulated by the <paramref name="subject"/>.
        /// </param>
        /// <param name="passthrough">
        /// A value indicating whether passthrough interfaces, methods and properties should be generated.
        /// </param>
        /// <param name="debuggerDisplay">
        /// A value indicating whether the debugger display should be generated.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the Monify attribute is present on the <paramref name="subject"/>, otherwise <see langword="false"/>.
        /// </returns>
        public static bool HasMonify(
            this INamedTypeSymbol subject,
            SemanticModel model,
            out ITypeSymbol value,
            out bool debuggerDisplay,
            out bool passthrough)
        {
            return subject.HasMonify(model, out value, out debuggerDisplay, out passthrough, out _);
        }

        /// <summary>
        /// Determines whether the subject has a Monify attribute and identifies its generation options.
        /// </summary>
        /// <param name="subject">The symbol to inspect.</param>
        /// <param name="model">The semantic model used to resolve attribute arguments.</param>
        /// <param name="value">The type encapsulated by the subject.</param>
        /// <param name="debuggerDisplay">Whether a debugger display should be generated.</param>
        /// <param name="passthrough">Whether passthrough members should be generated.</param>
        /// <param name="typeConverter">Whether a component model converter should be generated.</param>
        /// <returns>Whether the subject is annotated with the Monify attribute.</returns>
        public static bool HasMonify(
            this INamedTypeSymbol subject,
            SemanticModel model,
            out ITypeSymbol value,
            out bool debuggerDisplay,
            out bool passthrough,
            out bool typeConverter)
        {
            _ = subject.MustNotBeNull(message: HasMonifySubjectRequired);
            _ = model.MustNotBeNull(message: HasMonifyModelRequired);

            AttributeData data = subject
                .GetAttributes()
                .Where(attribute => attribute.AttributeClass is object && attribute.AttributeClass.IsMonify())
                .Select(attribute => attribute)
                .FirstOrDefault();

            if (data is object)
            {
                debuggerDisplay = GetBoolean(data, DebuggerDisplayArgumentName, model);
                passthrough = GetBoolean(data, PassthroughArgumentName, model);
                typeConverter = GetBoolean(data, TypeConverterArgumentName, model, defaultValue: false);

                return GetEncapsulatedValueType(data.AttributeClass, data, model, out value);
            }

            debuggerDisplay = true;
            passthrough = true;
            typeConverter = false;
            value = subject;

            return false;
        }

        private static bool GetEncapsulatedValueType(INamedTypeSymbol attribute, AttributeData data, SemanticModel model, out ITypeSymbol value)
        {
            if (attribute.IsGenericType && attribute.TypeArguments.Length == ExpectedGenericArgumentCountForMonifyAttribute)
            {
                value = attribute.TypeArguments.ElementAt(OffsetForEncapsulatedTypeOnMonifyAttribute);

                return true;
            }

            return GetTypeFromArgument(attribute, data, model, out value);
        }

        private static bool GetTypeFromArgument(INamedTypeSymbol attribute, AttributeData data, SemanticModel model, out ITypeSymbol value)
        {
            foreach (KeyValuePair<string, TypedConstant> argument in data.NamedArguments)
            {
                if (argument.Key == EncapsulatedValueTypeArgumentName
                 && argument.Value.Kind == TypedConstantKind.Type
                 && argument.Value.Value is ITypeSymbol symbol)
                {
                    value = symbol;

                    return true;
                }
            }

            value = attribute;

            return GetTypeFromArgumentSyntax(data, model, ref value);
        }

        private static bool GetTypeFromArgumentSyntax(AttributeData attribute, SemanticModel model, ref ITypeSymbol value)
        {
            var syntax = attribute.ApplicationSyntaxReference?.GetSyntax() as AttributeSyntax;

            if (syntax is null || syntax.ArgumentList is null)
            {
                return false;
            }

            AttributeArgumentSyntax type = syntax.ArgumentList.Arguments
                .FirstOrDefault(argument => argument.Expression is TypeOfExpressionSyntax
                                         && argument.NameEquals?.Name.Identifier.Text == nameof(Type));

            var typeOfSyntax = type?.Expression as TypeOfExpressionSyntax;

            if (typeOfSyntax is null)
            {
                return false;
            }

            ITypeSymbol symbol = model.GetTypeInfo(typeOfSyntax.Type).Type;

            if (symbol is null)
            {
                return false;
            }

            value = symbol;

            return true;
        }

        private static bool GetBoolean(AttributeData attribute, string name, SemanticModel model, bool defaultValue = true)
        {
            foreach (KeyValuePair<string, TypedConstant> argument in attribute.NamedArguments)
            {
                if (argument.Key == name
                 && argument.Value.Kind == TypedConstantKind.Primitive
                 && argument.Value.Value is bool value)
                {
                    return value;
                }
            }

            var syntax = attribute.ApplicationSyntaxReference?.GetSyntax() as AttributeSyntax;

            AttributeArgumentSyntax expression = syntax?.ArgumentList?.Arguments
                .FirstOrDefault(argument => argument.NameEquals?.Name.Identifier.Text == name);

            if (expression is object)
            {
                SemanticModel expressionModel = expression.SyntaxTree == model.SyntaxTree
                    ? model
                    : model.Compilation.GetSemanticModel(expression.SyntaxTree);

                Optional<object> constant = expressionModel.GetConstantValue(expression.Expression);

                if (constant.HasValue && constant.Value is bool value)
                {
                    return value;
                }
            }

            return defaultValue;
        }
    }
}
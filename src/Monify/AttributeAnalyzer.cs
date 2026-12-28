namespace Monify
{
    using System.Collections.Immutable;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Syntax;
    using Microsoft.CodeAnalysis.Diagnostics;
    using Monify.Semantics;
    using Monify.Syntax;
    using static Monify.AttributeAnalyzer_Resources;
    using Manager = System.Resources.ResourceManager;

    /// <summary>
    /// Analyzes types annotated with the Monify attribute.
    /// </summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class AttributeAnalyzer
        : DiagnosticAnalyzer
    {
        private const string Branch = "master";

        /// <inheritdoc/>
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(
            CompatibleTargetTypeRule,
            PartialTypeRule,
            SelfReferenceRule,
            CapturesStateRule);

        /// <summary>
        /// Gets the descriptor associated with the compatible target type rule (MONFY01).
        /// </summary>
        /// <value>
        /// The descriptor associated with the compatible target type rule (MONFY01).
        /// </value>
        internal static DiagnosticDescriptor CompatibleTargetTypeRule { get; } = new DiagnosticDescriptor(
            "MONFY01",
            GetResourceString(ResourceManager, nameof(CompatibleTargetTypeRuleTitle)),
            GetResourceString(ResourceManager, nameof(CompatibleTargetTypeRuleMessageFormat)),
            "Usage",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: GetResourceString(ResourceManager, nameof(CompatibleTargetTypeRuleDescription)),
            helpLinkUri: GetHelpLinkUri("MONFY01"));

        /// <summary>
        /// Gets the descriptor associated with the partial type rule (MONFY02).
        /// </summary>
        /// <value>
        /// The descriptor associated with the partial type rule (MONFY02).
        /// </value>
        internal static DiagnosticDescriptor PartialTypeRule { get; } = new DiagnosticDescriptor(
            "MONFY02",
            GetResourceString(ResourceManager, nameof(PartialTypeRuleTitle)),
            GetResourceString(ResourceManager, nameof(PartialTypeRuleMessageFormat)),
            "Usage",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: GetResourceString(ResourceManager, nameof(PartialTypeRuleDescription)),
            helpLinkUri: GetHelpLinkUri("MONFY02"));

        /// <summary>
        /// Gets the descriptor associated with the captures state rule (MONFY03).
        /// </summary>
        /// <value>
        /// The descriptor associated with the captures state rule (MONFY03).
        /// </value>
        internal static DiagnosticDescriptor CapturesStateRule { get; } = new DiagnosticDescriptor(
            "MONFY03",
            GetResourceString(ResourceManager, nameof(CapturesStateTitle)),
            GetResourceString(ResourceManager, nameof(CapturesStateMessageFormat)),
            "Design",
            DiagnosticSeverity.Info,
            isEnabledByDefault: true,
            description: GetResourceString(ResourceManager, nameof(CapturesStateRuleDescription)),
            helpLinkUri: GetHelpLinkUri("MONFY03"));

        /// <summary>
        /// Gets the descriptor associated with the self reference rule (MONFY04).
        /// </summary>
        /// <value>
        /// The descriptor associated with the self reference rule (MONFY04).
        /// </value>
        internal static DiagnosticDescriptor SelfReferenceRule { get; } = new DiagnosticDescriptor(
            "MONFY04",
            GetResourceString(ResourceManager, nameof(SelfReferenceTitle)),
            GetResourceString(ResourceManager, nameof(SelfReferenceMessageFormat)),
            "Usage",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: GetResourceString(ResourceManager, nameof(SelfReferenceRuleDescription)),
            helpLinkUri: GetHelpLinkUri("MONFY04"));

        /// <inheritdoc/>
        public sealed override void Initialize(AnalysisContext context)
        {
            _ = context.MustNotBeNull(message: InitializeContextRequired);

            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSyntaxNodeAction(AnalyzeNode, SyntaxKind.Attribute);
        }

        /// <summary>
        /// Analyses the location at which the matching attribute has been detected.
        /// </summary>
        /// <param name="attribute">
        /// The syntax for the detected attribute.
        /// </param>
        /// <param name="context">
        /// The analysis context, providing access to the semantic model and facilitating reporting.
        /// </param>
        /// <param name="location">
        /// The location at which the attribute was identified.
        /// </param>
        private static void Analyze(AttributeSyntax attribute, SyntaxNodeAnalysisContext context, Location location)
        {
            if (IsViolatingCompatibleTargetTypeRule(attribute, out TypeDeclarationSyntax type))
            {
                Raise(context, CompatibleTargetTypeRule, location);

                return;
            }

            if (IsViolatingPartialTypeRule(type, out string identifier))
            {
                Raise(context, PartialTypeRule, location, identifier);

                return;
            }

            if (IsViolatingSelfReferenceRule(context, type, out identifier, out INamedTypeSymbol symbol, out ITypeSymbol value))
            {
                Raise(context, SelfReferenceRule, location, identifier);

                return;
            }

            if (IsViolatingCapturesStateRule(symbol, value))
            {
                Raise(context, CapturesStateRule, location, identifier);
            }
        }

        private static void AnalyzeNode(SyntaxNodeAnalysisContext context)
        {
            var attribute = context.Node as AttributeSyntax;

            if (attribute is null)
            {
                return;
            }

            IMethodSymbol symbol = GetSymbol<IMethodSymbol>(context, attribute);

            if (symbol is null || !IsMatch(symbol))
            {
                return;
            }

            Location location = attribute.GetLocation();

            Analyze(attribute, context, location);
        }

        private static string GetHelpLinkUri(string ruleId)
        {
            return $"https://github.com/MooVC/Monify/blob/{Branch}/docs/rules/{ruleId}.md";
        }

        private static LocalizableResourceString GetResourceString(Manager manager, string name)
        {
            return new LocalizableResourceString(name, manager, typeof(AttributeAnalyzer_Resources));
        }

        private static TSymbol GetSymbol<TSymbol>(SyntaxNodeAnalysisContext context, SyntaxNode syntax)
            where TSymbol : class, ISymbol
        {
            if (syntax is null)
            {
                return default;
            }

            if (typeof(INamedTypeSymbol).IsAssignableFrom(typeof(TSymbol)))
            {
                return context
                    .SemanticModel
                    .GetDeclaredSymbol(syntax, cancellationToken: context.CancellationToken) as TSymbol;
            }

            return context
                .SemanticModel
                .GetSymbolInfo(syntax, cancellationToken: context.CancellationToken)
                .Symbol as TSymbol;
        }

        private static bool IsMatch(IMethodSymbol symbol)
        {
            return symbol.ContainingType is object
                && symbol.ContainingType.IsMonify();
        }

        private static bool IsViolatingSelfReferenceRule(
            SyntaxNodeAnalysisContext context,
            TypeDeclarationSyntax type,
            out string identifier,
            out INamedTypeSymbol symbol,
            out ITypeSymbol value)
        {
            symbol = GetSymbol<INamedTypeSymbol>(context, type);
            identifier = symbol?.Name;
            value = default;

            if (symbol is null || !symbol.HasMonify(context.SemanticModel, out value))
            {
                return false;
            }

            return SymbolEqualityComparer.IncludeNullability.Equals(symbol, value);
        }

        private static bool IsViolatingCapturesStateRule(INamedTypeSymbol symbol, ITypeSymbol value)
        {
            return symbol is null || !symbol.IsStateless(value, out _);
        }

        private static bool IsViolatingCompatibleTargetTypeRule(AttributeSyntax attribute, out TypeDeclarationSyntax type)
        {
            type = attribute.Parent?.Parent as TypeDeclarationSyntax;

            return type is null;
        }

        private static bool IsViolatingPartialTypeRule(TypeDeclarationSyntax parent, out string identifier)
        {
            identifier = default;

            while (parent is object)
            {
                if (!parent.IsPartial())
                {
                    identifier = parent.Identifier.Text;

                    return true;
                }

                parent = parent.Parent as TypeDeclarationSyntax;
            }

            return false;
        }

        private static void Raise(SyntaxNodeAnalysisContext context, DiagnosticDescriptor descriptor, Location location, params object[] messageArgs)
        {
            var diagnostic = Diagnostic.Create(descriptor, location, messageArgs);

            context.ReportDiagnostic(diagnostic);
        }
    }
}
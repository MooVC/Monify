namespace Monify.Syntax
{
    using Light.GuardClauses;
    using Monify.Model;
    using MooVC.Syntax.CSharp;

    using static Monify.Syntax.ConversionExtensions_ToSource_Resources;
    using Conversion = MooVC.Syntax.CSharp.Conversion;

    internal static partial class ConversionExtensions
    {
        public static Source ToSource(this Conversion conversion, Subject subject, string hint)
        {
            _ = conversion.MustNotBeNull(message: ToSourceConversionRequired);
            _ = subject.MustNotBeNull(message: ToSourceSubjectRequired);
            _ = hint.MustNotBeNullOrWhiteSpace(message: ToSourceHintRequired);

            Class operand = Class.Undefined.Named(subject.GetSelfType());
            return subject.ToSource(hint, conversion.ToSnippet(Configuration.Options, operand));
        }
    }
}
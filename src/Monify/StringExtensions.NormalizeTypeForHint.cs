namespace Monify
{
    using System.Text;
    using Light.GuardClauses;

    using static Monify.StringExtensions_NormalizeTypeForHint_Resources;

    internal static partial class StringExtensions
    {
        public static string NormalizeTypeForHint(this string value)
        {
            _ = value.MustNotBeNullOrWhiteSpace(message: NormalizeTypeForHintValueRequired);

            var builder = new StringBuilder(value.Length);

            foreach (char character in value)
            {
                _ = char.IsLetterOrDigit(character)
                    ? builder.Append(character)
                    : builder.Append(string.Empty);
            }

            return builder.ToString();
        }
    }
}
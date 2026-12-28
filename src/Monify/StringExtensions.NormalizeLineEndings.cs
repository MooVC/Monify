namespace Monify
{
    using Light.GuardClauses;

    using static Monify.StringExtensions_NormalizeLineEndings_Resources;

    /// <summary>
    /// Provides extensions relating to <see langword="string"/>.
    /// </summary>
    internal static partial class StringExtensions
    {
        /// <summary>
        /// Normalizes all line endings to line feeds.
        /// </summary>
        /// <param name="input">
        /// The input string to process.
        /// </param>
        /// <returns>
        /// A new string with all line endings normalized to line feeds.
        /// </returns>
        public static string NormalizeLineEndings(this string input)
        {
            _ = input.MustNotBeNull(message: NormalizeLineEndingsInputRequired);

            return input
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");
        }
    }
}
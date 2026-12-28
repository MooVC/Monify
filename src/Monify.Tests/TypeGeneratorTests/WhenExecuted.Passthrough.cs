namespace Monify.TypeGeneratorTests;

using Microsoft.CodeAnalysis;

public sealed partial class WhenExecuted
{
    [Test]
    public void GivenTwoConstrainedTypeParametersThenThePassthroughMethodCompilesWithSeparateClauses()
    {
        // Arrange
        const string Code = """
            public sealed class CustomerAttribute
            {
                public CustomerAttribute Set<TKey, TValue>(TKey key, TValue value)
                    where TKey : class
                    where TValue : struct
                {
                    return this;
                }
            }

            [Monify.Monify<CustomerAttribute>(Passthrough = true)]
            public partial class Customer { }
            """;
        const string Expected = """
                public global::CustomerAttribute Set<TKey, TValue>(TKey key, TValue value)
                    where TKey : class
                    where TValue : struct
            """;

        // Act
        GeneratorDriverRunResult result = Generate(Code).Result;
        string source = result.Results
            .SelectMany(generator => generator.GeneratedSources)
            .Single(source => source.HintName.Contains(".Methods.Set.", StringComparison.Ordinal))
            .SourceText
            .ToString();

        // Assert
        source.ShouldContain(Expected.NormalizeLineEndings());
        source.ShouldNotContain("/**/");
    }
}
namespace Monify.Semantics.ITypeSymbolExtensionsTests;

using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Monify.Semantics;
using static Monify.Semantics.ITypeSymbolExtensions_Resources;

public sealed class WhenHasConstructorForIsCalled
{
    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ITypeSymbolExtensions.HasConstructorFor(default!, []);

        // Act & Assert
        GuardAssertions.Null(act, "value", HasConstructorForValueRequired);
    }

    [Test]
    public void GivenNullConstructorsThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => ITypeSymbolExtensions.HasConstructorFor(GuardInputs.Symbol, default!);

        // Act & Assert
        GuardAssertions.Null(act, "constructors", HasConstructorForConstructorsRequired);
    }

    [Test]
    public void GivenMatchingConstructorThenTrueIsReturned()
    {
        // Arrange
        const string declarations = """
            namespace Sample;

            public sealed class Target
            {
                public Target(int value)
                {
                }
            }
            """;

        CSharpParseOptions options = new(LanguageVersion.CSharp11);
        SyntaxTree[] trees =
        [
            CSharpSyntaxTree.ParseText(declarations, options),
        ];

        MetadataReference[] references =
        [
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
        ];

        var compilation = CSharpCompilation.Create(
            "Sample",
            trees,
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        INamedTypeSymbol? subject = compilation.GetTypeByMetadataName("Sample.Target");
        _ = subject.ShouldNotBeNull();

        IMethodSymbol[] constructors = subject.InstanceConstructors.ToArray();
        ITypeSymbol value = compilation.GetSpecialType(SpecialType.System_Int32);

        // Act
        bool result = value.HasConstructorFor(constructors);

        // Assert
        result.ShouldBeTrue();
    }

    [Test]
    public void GivenNonMatchingConstructorThenFalseIsReturned()
    {
        // Arrange
        const string declarations = """
            namespace Sample;

            public sealed class Target
            {
                public Target(string value)
                {
                }
            }
            """;

        CSharpParseOptions options = new(LanguageVersion.CSharp11);
        SyntaxTree[] trees =
        [
            CSharpSyntaxTree.ParseText(declarations, options),
        ];

        MetadataReference[] references =
        [
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
        ];

        var compilation = CSharpCompilation.Create(
            "Sample",
            trees,
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        INamedTypeSymbol? subject = compilation.GetTypeByMetadataName("Sample.Target");
        _ = subject.ShouldNotBeNull();

        IMethodSymbol[] constructors = subject.InstanceConstructors.ToArray();
        ITypeSymbol value = compilation.GetSpecialType(SpecialType.System_Int32);

        // Act
        bool result = value.HasConstructorFor(constructors);

        // Assert
        result.ShouldBeFalse();
    }
}
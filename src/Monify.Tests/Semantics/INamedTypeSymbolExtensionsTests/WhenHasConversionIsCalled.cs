namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Monify.Semantics;

public sealed class WhenHasConversionIsCalled
{
    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasConversion(null!, GuardInputs.Symbol, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "subject", INamedTypeSymbolExtensions_HasConversion_Resources.HasConversionSubjectRequired);
    }

    [Test]
    public void GivenNullParameterThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasConversion(GuardInputs.Symbol, null!, GuardInputs.Symbol);

        // Act & Assert
        GuardAssertions.Null(act, "parameter", INamedTypeSymbolExtensions_HasConversion_Resources.HasConversionParameterRequired);
    }

    [Test]
    public void GivenNullResultThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasConversion(GuardInputs.Symbol, GuardInputs.Symbol, null!);

        // Act & Assert
        GuardAssertions.Null(act, "result", INamedTypeSymbolExtensions_HasConversion_Resources.HasConversionResultRequired);
    }

    [Test]
    public void GivenInvalidOperatorNameThenArgumentIsRejected()
    {
        // Arrange
        Action<string> act = text => INamedTypeSymbolExtensions.HasConversion(GuardInputs.Symbol, GuardInputs.Symbol, GuardInputs.Symbol, text);

        // Act & Assert
        GuardAssertions.RequiredText(act, "operatorName", INamedTypeSymbolExtensions_HasConversion_Resources.HasConversionOperatorNameRequired);
    }

    [Test]
    public void GivenNullableValueTypeThenConversionIsNotDetectedForNonNullableValueType()
    {
        // Arrange
        const string declarations = """
            namespace Sample;

            public sealed class Wrapper
            {
                public static implicit operator Wrapper(int? value) => new();
            }
            """;

        CSharpParseOptions options = new(LanguageVersion.CSharp11);
        SyntaxTree tree = CSharpSyntaxTree.ParseText(declarations, options);

        MetadataReference[] references =
        [
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
        ];

        var compilation = CSharpCompilation.Create(
            "Sample",
            [tree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        INamedTypeSymbol? wrapper = compilation.GetTypeByMetadataName("Sample.Wrapper");
        ITypeSymbol? @int = compilation.GetSpecialType(SpecialType.System_Int32);

        _ = wrapper.ShouldNotBeNull();
        _ = @int.ShouldNotBeNull();

        // Act
        bool hasConversionTo = wrapper.HasConversion(@int, wrapper);

        // Assert
        hasConversionTo.ShouldBeFalse();
    }

    [Test]
    public void GivenNonNullableValueTypeThenConversionIsDetected()
    {
        // Arrange
        const string declarations = """
            namespace Sample;

            public sealed class Wrapper
            {
                public static implicit operator int(Wrapper subject) => 0;

                public static implicit operator Wrapper(int value) => new();
            }
            """;

        CSharpParseOptions options = new(LanguageVersion.CSharp11);
        SyntaxTree tree = CSharpSyntaxTree.ParseText(declarations, options);

        MetadataReference[] references =
        [
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
        ];

        var compilation = CSharpCompilation.Create(
            "Sample",
            [tree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        INamedTypeSymbol? wrapper = compilation.GetTypeByMetadataName("Sample.Wrapper");
        ITypeSymbol? @int = compilation.GetSpecialType(SpecialType.System_Int32);

        _ = wrapper.ShouldNotBeNull();
        _ = @int.ShouldNotBeNull();

        // Act
        bool hasConversionFrom = wrapper.HasConversion(wrapper, @int);
        bool hasConversionTo = wrapper.HasConversion(@int, wrapper);

        // Assert
        hasConversionFrom.ShouldBeTrue();
        hasConversionTo.ShouldBeTrue();
    }

    [Test]
    public void GivenNullableReferenceAnnotationsThenConversionIsDetected()
    {
        // Arrange
        const string declarations = """
            #nullable enable

            namespace Sample;

            public sealed class Wrapper
            {
                public static implicit operator string?(Wrapper subject) => string.Empty;

                public static implicit operator Wrapper(string? value) => new();
            }
            """;

        CSharpParseOptions options = new(LanguageVersion.CSharp11);
        SyntaxTree tree = CSharpSyntaxTree.ParseText(declarations, options);

        MetadataReference[] references =
        [
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
        ];

        var compilation = CSharpCompilation.Create(
            "Sample",
            [tree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        INamedTypeSymbol? wrapper = compilation.GetTypeByMetadataName("Sample.Wrapper");
        ITypeSymbol? @string = compilation.GetSpecialType(SpecialType.System_String);

        _ = wrapper.ShouldNotBeNull();
        _ = @string.ShouldNotBeNull();

        // Act
        bool hasConversionFrom = wrapper.HasConversion(wrapper, @string);
        bool hasConversionTo = wrapper.HasConversion(@string, wrapper);

        // Assert
        hasConversionFrom.ShouldBeTrue();
        hasConversionTo.ShouldBeTrue();
    }
}
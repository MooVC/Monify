namespace Monify.TypeGeneratorTests;

using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Monify.Semantics;

public sealed partial class WhenExecuted
{
    private const string Json = "42";
    private const string JsonConverterHint = ".Sample.JsonConverter.g.cs";
    private const int SampleValue = 42;

    [Test]
    [Arguments("partial class")]
    [Arguments("partial record")]
    [Arguments("partial struct")]
    [Arguments("readonly partial struct")]
    [Arguments("partial record struct")]
    public void GivenUnannotatedTypeThenGeneratedConverterRoundTripsValue(string declaration)
    {
        // Arrange
        string code = $$"""
            using Monify;
            [Monify<int>(Passthrough = false)]
            public {{declaration}} Sample { }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult result) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        object instance = Activator
            .CreateInstance(type, SampleValue)
            .ShouldNotBeNull();

        string json = JsonSerializer.Serialize(instance, type);

        object restored = JsonSerializer
            .Deserialize(json, type)
            .ShouldNotBeNull();

        // Assert
        result.Results
            .SelectMany(generator => generator.GeneratedSources)
            .ShouldContain(source => source.HintName == JsonConverterHint);

        type
            .GetCustomAttribute<JsonConverterAttribute>()
            .ShouldNotBeNull()
            .ConverterType
            .ShouldBe(type.GetNestedType("Converter"));

        json.ShouldBe(Json);
        restored.ShouldBe(instance);
    }

    [Test]
    [Arguments("Sample", "public partial class Sample { }")]
    [Arguments("Sample`1", "public partial class Sample<T> { }")]
    [Arguments("Outer`1+Sample", "public partial class Outer<T> { public partial class Sample { } }")]
    public void GivenConflictingFrameworkTypeNamesThenGeneratedConverterRoundTripsValue(string typeName, string declaration)
    {
        // Arrange
        const string namespaceName = "MooVC.Syntax.CSharp";

        declaration = declaration.Replace(
            "public partial class Sample",
            "[Monify<int>(Passthrough = false)] public partial class Sample",
            StringComparison.Ordinal);

        string code = $$"""
            using Monify;

            namespace {{namespaceName}}
            {
                public abstract class Type { }
                public static class Activator { }
                {{declaration}}
            }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType(namespaceName + "." + typeName)
            .ShouldNotBeNull();

        if (type.IsGenericTypeDefinition)
        {
            Type[] arguments = Enumerable
                .Repeat(typeof(int), type.GetGenericArguments().Length)
                .ToArray();

            type = type.MakeGenericType(arguments);
        }

        object instance = Activator
            .CreateInstance(type, SampleValue)
            .ShouldNotBeNull();

        string json = JsonSerializer.Serialize(instance, type);

        object restored = JsonSerializer
            .Deserialize(json, type)
            .ShouldNotBeNull();

        // Assert
        json.ShouldBe(Json);
        restored.ShouldBe(instance);
    }

    [Test]
    [Arguments("Sample`1", "public partial class Sample<T> { }", "Sample_1JsonConverterFactory")]
    [Arguments(
        "Outer`1+Sample",
        "public partial class Outer<T> { public partial class Sample { } }",
        "Outer_1_SampleJsonConverterFactory")]
    [Arguments(
        "Outer`1+Sample`1",
        "public partial class Outer<T> { public partial class Sample<TValue> { } }",
        "Outer_1_Sample_1JsonConverterFactory")]
    [Arguments(
        "Outer`1+Sample",
        "public partial class Outer<T> { private partial class Sample { } }",
        "Outer_1_SampleJsonConverterFactory")]
    public void GivenGenericTypeThenFactoryRoundTripsValue(string typeName, string declaration, string factoryName)
    {
        // Arrange
        string code = "using Monify; " + declaration;

        code = code
            .Replace(
                "public partial class Sample",
                "[Monify<int>(Passthrough = false)] public partial class Sample",
                StringComparison.Ordinal)
            .Replace(
                "private partial class Sample",
                "[Monify<int>(Passthrough = false)] private partial class Sample",
                StringComparison.Ordinal);

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type definition = assembly
            .GetType(typeName)
            .ShouldNotBeNull();

        Type[] arguments = Enumerable
            .Repeat(typeof(int), definition.GetGenericArguments().Length)
            .ToArray();

        Type type = definition.MakeGenericType(arguments);

        object instance = Activator
            .CreateInstance(type, SampleValue)
            .ShouldNotBeNull();

        string json = JsonSerializer.Serialize(instance, type);

        object restored = JsonSerializer
            .Deserialize(json, type)
            .ShouldNotBeNull();

        // Assert
        type
            .GetCustomAttribute<JsonConverterAttribute>()
            .ShouldNotBeNull()
            .ConverterType
            .ShouldBe(assembly.GetType(factoryName));

        json.ShouldBe(Json);
        restored.ShouldBe(instance);
    }

    [Test]
    public void GivenAnnotatedTypeThenExistingConverterIsPreserved()
    {
        // Arrange
        const string customJson = "\"custom\"";

        const string code = """
            using System;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using Monify;

            [Monify<int>(Passthrough = false)]
            [JsonConverter(typeof(ExistingConverter))]
            public partial class Sample { }

            public sealed class ExistingConverter : JsonConverter<Sample>
            {
                public override Sample Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => new Sample(42);
                public override void Write(Utf8JsonWriter writer, Sample value, JsonSerializerOptions options) => writer.WriteStringValue("custom");
            }
            """;

        CSharpCompilation compilation = JsonCompilation.Create(code);

        INamedTypeSymbol symbol = compilation
            .GetTypeByMetadataName("Sample")
            .ShouldNotBeNull();

        var subject = symbol.ToSubject(
            compilation,
            compilation.GetSemanticModel(
                compilation.SyntaxTrees
                    .Single()),
            [],
            compilation.GetSpecialType(SpecialType.System_Int32));

        // Act
        (Assembly assembly, GeneratorDriverRunResult result) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        object instance = Activator
            .CreateInstance(type, SampleValue)
            .ShouldNotBeNull();

        string json = JsonSerializer.Serialize(instance, type);

        object restored = JsonSerializer
            .Deserialize(json, type)
            .ShouldNotBeNull();

        // Assert
        subject
            .ShouldNotBeNull()
            .Serialization
            .HasJsonConverter
            .ShouldBeTrue();

        result.Results
            .SelectMany(generator => generator.GeneratedSources)
            .ShouldNotContain(source => source.HintName.Contains("JsonConverter", StringComparison.Ordinal));

        type
            .GetNestedType("Converter")
            .ShouldBeNull();

        json.ShouldBe(customJson);
        restored.ShouldBe(instance);
    }

    [Test]
    [Arguments("string", "\"sample\"")]
    [Arguments("int[]", "[1,2,3]")]
    [Arguments("int?", "null")]
    [Arguments("string", "null")]
    public void GivenEncapsulatedValueThenJsonShapeIsPreserved(string valueType, string json)
    {
        // Arrange
        string code = $$"""
            using Monify;
            [Monify<{{valueType}}>]
            public partial struct Sample { }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        object restored = JsonSerializer
            .Deserialize(json, type)
            .ShouldNotBeNull();

        string actual = JsonSerializer.Serialize(restored, type);

        // Assert
        actual.ShouldBe(json);
    }

    [Test]
    public void GivenSerializerOptionsThenOptionsAreForwardedToEncapsulatedValue()
    {
        // Arrange
        const string expectedJson = "\"42\"";

        const string code = """
            using Monify;
            [Monify<int>(Passthrough = false)]
            public partial struct Sample { }
            """;

        var options = new JsonSerializerOptions
        {
            NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString,
        };

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        object restored = JsonSerializer
            .Deserialize(expectedJson, type, options)
            .ShouldNotBeNull();

        string actual = JsonSerializer.Serialize(restored, type, options);

        // Assert
        actual.ShouldBe(expectedJson);

        restored
            .ToString()
            .ShouldBe(Json);
    }

    private static (Assembly Assembly, GeneratorDriverRunResult Result) Generate(string code)
    {
        CSharpCompilation compilation = JsonCompilation.Create(code);

        ISourceGenerator[] generators =
        [
            new AttributeGenerator().AsSourceGenerator(),
            new HashCodeGenerator().AsSourceGenerator(),
            new SequenceEqualityComparerGenerator().AsSourceGenerator(),
            new TypeGenerator().AsSourceGenerator(),
        ];

        var options = (CSharpParseOptions)compilation.SyntaxTrees
            .Single()
            .Options;

        GeneratorDriver driver = CSharpGeneratorDriver.Create(generators, parseOptions: options);
        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation output, out ImmutableArray<Diagnostic> diagnostics);
        diagnostics.ShouldBeEmpty();

        using var stream = new MemoryStream();
        EmitResult emitted = output.Emit(stream);

        emitted.Diagnostics
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .ShouldBeEmpty();

        emitted.Success.ShouldBeTrue();

        stream.Position = 0;

        return (
            AssemblyLoadContext.Default
                .LoadFromStream(stream),
            driver.GetRunResult());
    }
}
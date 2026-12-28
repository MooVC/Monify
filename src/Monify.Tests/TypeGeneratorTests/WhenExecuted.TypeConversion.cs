namespace Monify.TypeGeneratorTests;

using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using Microsoft.CodeAnalysis;

public sealed partial class WhenExecuted
{
    [Test]
    public void GivenSupportedScalarValuesThenConvertersAreDiscoveredAndRoundTripValues()
    {
        // Arrange
        (string Name, string ValueType, Type? RuntimeType, string Text)[] cases =
        [
            ("Text", "string", typeof(string), "GZip"),
            ("Boolean", "bool", typeof(bool), "True"),
            ("Character", "char", typeof(char), "A"),
            ("Byte", "byte", typeof(byte), "42"),
            ("SignedByte", "sbyte", typeof(sbyte), "-42"),
            ("Short", "short", typeof(short), "-42"),
            ("UnsignedShort", "ushort", typeof(ushort), "42"),
            ("Integer", "int", typeof(int), "-42"),
            ("UnsignedInteger", "uint", typeof(uint), "42"),
            ("Long", "long", typeof(long), "-42"),
            ("UnsignedLong", "ulong", typeof(ulong), "42"),
            ("Single", "float", typeof(float), "12.5"),
            ("Double", "double", typeof(double), "12.5"),
            ("Decimal", "decimal", typeof(decimal), "12.5"),
            ("Identifier", "System.Guid", typeof(Guid), "ad092ff5-8af1-475a-b1ae-5530a88fb09a"),
            ("Date", "System.DateTime", typeof(DateTime), "2026-12-03"),
            ("Offset", "System.DateTimeOffset", typeof(DateTimeOffset), "2026-12-03T12:30:00+02:00"),
            ("Duration", "System.TimeSpan", typeof(TimeSpan), "01:02:03"),
            ("CalendarDate", "System.DateOnly", typeof(DateOnly), "2026-12-03"),
            ("ClockTime", "System.TimeOnly", typeof(TimeOnly), "12:30:00"),
            ("Enumeration", "Strategy", default, "Fast"),
        ];

        string declarations = string.Join(
            Environment.NewLine,
            cases.Select(sample =>
                $"[Monify.Monify<{sample.ValueType}>(Passthrough = false, TypeConverter = true)] "
                + $"public partial struct {sample.Name} {{ }}"));

        string code = "public enum Strategy { None, Fast }" + Environment.NewLine + declarations;

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        // Assert
        foreach ((string Name, string ValueType, Type? RuntimeType, string Text) sample in cases)
        {
            Type type = assembly
                .GetType(sample.Name)
                .ShouldNotBeNull();

            Type valueType = sample.RuntimeType ?? assembly
                .GetType(sample.ValueType)
                .ShouldNotBeNull();

            TypeConverter valueConverter = TypeDescriptor.GetConverter(valueType);

            object value = valueConverter
                .ConvertFromInvariantString(sample.Text)
                .ShouldNotBeNull();

            object expected = Activator
                .CreateInstance(type, value)
                .ShouldNotBeNull();

            TypeConverter converter = TypeDescriptor.GetConverter(type);

            type
                .GetCustomAttribute<TypeConverterAttribute>()
                .ShouldNotBeNull();

            converter
                .CanConvertFrom(typeof(string))
                .ShouldBeTrue();

            converter
                .CanConvertTo(typeof(string))
                .ShouldBeTrue();

            object restored = converter
                .ConvertFromInvariantString(sample.Text)
                .ShouldNotBeNull();

            restored.ShouldBe(expected);

            string text = converter
                .ConvertToInvariantString(restored)
                .ShouldNotBeNull();

            if (value is not (DateTime or DateTimeOffset or DateOnly or TimeOnly or TimeSpan))
            {
                text.ShouldBe(valueConverter.ConvertToInvariantString(value));
            }

            converter
                .ConvertFromInvariantString(text)
                .ShouldBe(expected);
        }
    }

    [Test]
    [Arguments("partial class")]
    [Arguments("partial record")]
    [Arguments("partial struct")]
    [Arguments("readonly partial struct")]
    [Arguments("partial record struct")]
    [Arguments("readonly partial record struct")]
    public void GivenSupportedDeclarationThenComponentConverterIsRegistered(string declaration)
    {
        // Arrange
        string code = $$"""
            [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
            public {{declaration}} Sample { }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult result) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        TypeConverter converter = TypeDescriptor.GetConverter(type);

        object restored = converter
            .ConvertFromInvariantString(Json)
            .ShouldNotBeNull();

        // Assert
        result.Results
            .SelectMany(generator => generator.GeneratedSources)
            .ShouldContain(source => source.HintName.EndsWith(".TypeConverter.g.cs", StringComparison.Ordinal));

        restored.ShouldBe(Activator.CreateInstance(type, SampleValue));

        converter
            .ConvertToInvariantString(restored)
            .ShouldBe(Json);
    }

    [Test]
    [Arguments("Sample`1", "[Monify.Monify<int>(Passthrough = false, TypeConverter = true)] public partial class Sample<T> { }")]
    [Arguments(
        "Outer`1+Sample",
        "public partial class Outer<T> { [Monify.Monify<int>(Passthrough = false, TypeConverter = true)] public partial struct Sample { } }")]
    [Arguments(
        "Outer`1+Sample`1",
        "public partial class Outer<T> { [Monify.Monify<int>(Passthrough = false, TypeConverter = true)] private partial class Sample<TValue> { } }")]
    public void GivenGenericOrNestedTypeThenClosedConverterIsDiscovered(string typeName, string declaration)
    {
        // Arrange
        string code = "namespace Conflicts { public class Type { } public class TypeDescriptor { } " + declaration + " }";

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type definition = assembly
            .GetType("Conflicts." + typeName)
            .ShouldNotBeNull();

        Type[] arguments = Enumerable
            .Repeat(typeof(int), definition.GetGenericArguments().Length)
            .ToArray();

        Type type = definition.MakeGenericType(arguments);
        TypeConverter converter = TypeDescriptor.GetConverter(type);

        object restored = converter
            .ConvertFromInvariantString(Json)
            .ShouldNotBeNull();

        // Assert
        restored
            .GetType()
            .ShouldBe(type);

        restored.ShouldBe(Activator.CreateInstance(type, SampleValue));

        converter
            .ConvertToInvariantString(restored)
            .ShouldBe(Json);
    }

    [Test]
    [Arguments("type")]
    [Arguments("base")]
    [Arguments("interface")]
    public void GivenExistingComponentConverterThenUserConversionIsPreserved(string declaration)
    {
        // Arrange
        const string customText = "custom";

        string code = $$"""
            using System;
            using System.ComponentModel;
            using System.Globalization;
            using ConverterAttribute = System.ComponentModel.TypeConverterAttribute;

            {{(declaration == "interface" ? "[ConverterAttribute(typeof(ExistingConverter))]" : string.Empty)}}
            public interface IValue { }

            {{(declaration == "base" ? "[ConverterAttribute(typeof(ExistingConverter))]" : string.Empty)}}
            public class BaseValue { }

            [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
            {{(declaration == "type" ? "[ConverterAttribute(typeof(ExistingConverter))]" : string.Empty)}}
            public partial class Sample : BaseValue, IValue { }

            public sealed class ExistingConverter : TypeConverter
            {
                public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) => sourceType == typeof(string);
                public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) => new Sample(42);
                public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => destinationType == typeof(string);
                public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) => "custom";
            }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult result) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        TypeConverter converter = TypeDescriptor.GetConverter(type);

        object restored = converter
            .ConvertFromInvariantString(customText)
            .ShouldNotBeNull();

        // Assert
        converter
            .GetType()
            .ShouldBe(assembly.GetType("ExistingConverter"));

        TypeDescriptor
            .GetAttributes(type)
            .OfType<TypeConverterAttribute>()
            .Count()
            .ShouldBe(1);

        result.Results
            .SelectMany(generator => generator.GeneratedSources)
            .ShouldNotContain(source => source.HintName.EndsWith(".TypeConverter.g.cs", StringComparison.Ordinal));

        restored.ShouldBe(Activator.CreateInstance(type, SampleValue));

        converter
            .ConvertToInvariantString(restored)
            .ShouldBe(customText);
    }

    [Test]
    public void GivenExistingConverterNamesThenGeneratedNamesAvoidTheUserTypes()
    {
        // Arrange
        const string code = """
            public sealed class Sample_1TypeConverterAdapter { }

            [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
            public partial class Sample<T>
            {
                public sealed class ComponentTypeConverter { }
            }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type definition = assembly
            .GetType("Sample`1")
            .ShouldNotBeNull();

        Type type = definition.MakeGenericType(typeof(int));
        TypeConverter converter = TypeDescriptor.GetConverter(type);

        object restored = converter
            .ConvertFromInvariantString(Json)
            .ShouldNotBeNull();

        // Assert
        assembly
            .GetType("Sample_1TypeConverterAdapter")
            .ShouldNotBeNull()
            .BaseType
            .ShouldBe(typeof(object));

        type
            .GetNestedType("ComponentTypeConverter")
            .ShouldNotBeNull()
            .BaseType
            .ShouldBe(typeof(object));

        converter
            .GetType()
            .ShouldNotBe(assembly.GetType("Sample_1TypeConverterAdapter"));

        restored.ShouldBe(Activator.CreateInstance(type, SampleValue));

        converter
            .ConvertToInvariantString(restored)
            .ShouldBe(Json);
    }

    [Test]
    [Arguments("int[]")]
    [Arguments("System.Collections.Immutable.ImmutableArray<string>")]
    [Arguments("Payload")]
    [Arguments("Inner?")]
    public void GivenUnsupportedValueThenComponentConversionIsNotAdvertised(string valueType)
    {
        // Arrange
        string code = $$"""
            public sealed class Payload { }
            [Monify.Monify<int>(Passthrough = false)]
            public partial struct Inner { }
            [Monify.Monify<{{valueType}}>(Passthrough = false, TypeConverter = true)]
            public partial struct Sample { }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        // Assert
        type
            .GetCustomAttribute<TypeConverterAttribute>()
            .ShouldBeNull();

        TypeDescriptor
            .GetConverter(type)
            .CanConvertFrom(typeof(string))
            .ShouldBeFalse();
    }

    [Test]
    public void GivenExplicitCultureThenParsingAndFormattingUseThatCulture()
    {
        // Arrange
        const string text = "12,5";
        const decimal expectedValue = 12.5M;
        const string code = "[Monify.Monify<decimal>(Passthrough = false, TypeConverter = true)] public partial struct Sample { }";
        var culture = CultureInfo.GetCultureInfo("fr-FR");
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        TypeConverter converter = TypeDescriptor.GetConverter(type);

        // Act
        object restored = converter
            .ConvertFrom(default, culture, text)
            .ShouldNotBeNull();

        object? actual = converter.ConvertTo(default, culture, restored, typeof(string));

        // Assert
        restored.ShouldBe(Activator.CreateInstance(type, expectedValue));
        actual.ShouldBe(text);
    }

    [Test]
    public void GivenInvalidScalarTextThenConversionFails()
    {
        // Arrange
        const string text = "invalid-number";
        const string code = "[Monify.Monify<int>(Passthrough = false, TypeConverter = true)] public partial struct Sample { }";
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        TypeConverter converter = TypeDescriptor.GetConverter(type);

        // Act
        Action act = () => converter.ConvertFromInvariantString(text);

        // Assert
        act.ShouldThrow<ArgumentException>();
    }

    [Test]
    public void GivenNullableOrNestedScalarThenStringConversionReachesTheUnderlyingValue()
    {
        // Arrange
        const string code = """
            [Monify.Monify<int?>(Passthrough = false, TypeConverter = true)] public partial struct Optional { }
            [Monify.Monify<string>(Passthrough = false)] public partial struct Inner { }
            [Monify.Monify<Inner>(Passthrough = false, TypeConverter = true)] public partial struct Outer { }
            """;

        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type optional = assembly
            .GetType("Optional")
            .ShouldNotBeNull();

        Type outer = assembly
            .GetType("Outer")
            .ShouldNotBeNull();

        // Act
        TypeConverter optionalConverter = TypeDescriptor.GetConverter(optional);
        TypeConverter outerConverter = TypeDescriptor.GetConverter(outer);

        object restoredOptional = optionalConverter
            .ConvertFromInvariantString(Json)
            .ShouldNotBeNull();

        object restoredOuter = outerConverter
            .ConvertFromInvariantString(Json)
            .ShouldNotBeNull();

        // Assert
        restoredOptional.ShouldBe(Activator.CreateInstance(optional, SampleValue));

        optionalConverter
            .CanConvertFrom(typeof(int))
            .ShouldBeTrue();

        optionalConverter
            .ConvertFrom(SampleValue)
            .ShouldBe(restoredOptional);

        optionalConverter
            .ConvertToInvariantString(restoredOptional)
            .ShouldBe(Json);

        outerConverter
            .ConvertToInvariantString(restoredOuter)
            .ShouldBe(Json);

        optionalConverter
            .ConvertToInvariantString(optionalConverter.ConvertFromInvariantString(string.Empty))
            .ShouldBe(string.Empty);
    }

    [Test]
    [Arguments("Monify.Monify<int>(Passthrough = false, DebuggerDisplay = false, TypeConverter = true)")]
    [Arguments("Monify.Monify(Type = typeof(int), Passthrough = false, DebuggerDisplay = false, TypeConverter = true)")]
    [Arguments("Monify.Monify<int>(Passthrough = Settings.Disabled, DebuggerDisplay = Settings.Disabled, TypeConverter = Settings.Enabled)")]
    public void GivenOptionsOnAnInitiallyUnresolvedAttributeThenOptionsAreHonoredInTheSameGeneratorRun(string annotation)
    {
        // Arrange
        string code = $$"""
            public static class Settings { public const bool Disabled = false; public const bool Enabled = true; }
            [{{annotation}}]
            public partial struct Sample { }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult result) = Generate(code);

        GeneratedSourceResult[] sources = result.Results
            .SelectMany(generator => generator.GeneratedSources)
            .ToArray();

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        TypeConverter converter = TypeDescriptor.GetConverter(type);

        // Assert
        sources.ShouldNotContain(source => source.HintName.Contains(".Interfaces.", StringComparison.Ordinal)
            || source.HintName.Contains(".Methods.", StringComparison.Ordinal)
            || source.HintName.Contains(".Properties.", StringComparison.Ordinal)
            || source.HintName.EndsWith(".DebuggerDisplay.g.cs", StringComparison.Ordinal));

        converter
            .ConvertFromInvariantString(Json)
            .ShouldBe(Activator.CreateInstance(type, SampleValue));
    }

    [Test]
    public void GivenEnumWithDefaultPassthroughThenGeneratedTypeCompilesAndConvertsTheNamedValue()
    {
        // Arrange
        const string text = "Fast";

        const string code = """
            public enum Strategy { None, Fast }
            [Monify.Monify<Strategy>(TypeConverter = true)]
            public partial struct Sample { }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType("Sample")
            .ShouldNotBeNull();

        Type strategy = assembly
            .GetType("Strategy")
            .ShouldNotBeNull();

        TypeConverter converter = TypeDescriptor.GetConverter(type);

        object restored = converter
            .ConvertFromInvariantString(text)
            .ShouldNotBeNull();

        // Assert
        restored.ShouldBe(Activator.CreateInstance(type, Enum.Parse(strategy, text)));

        converter
            .ConvertToInvariantString(restored)
            .ShouldBe(text);
    }
}
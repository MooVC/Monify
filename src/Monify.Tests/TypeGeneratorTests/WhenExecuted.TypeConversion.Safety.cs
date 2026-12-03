namespace Monify.TypeGeneratorTests;

using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using Microsoft.CodeAnalysis;

public sealed partial class WhenExecuted
{
    [Test]
    [Arguments("Monify.Monify<int>")]
    [Arguments("Monify.Monify(Type = typeof(int))")]
    [Arguments("Monify.Monify<int>(TypeConverter = false)")]
    [Arguments("Monify.Monify(Type = typeof(int), TypeConverter = false)")]
    [Arguments("Monify.Monify<int>(TypeConverter = Settings.Disabled)")]
    [Arguments("Monify.Monify(Type = typeof(int), TypeConverter = Settings.Disabled)")]
    public void GivenConverterGenerationIsNotEnabledThenComponentConversionIsNotAdvertised(string annotation)
    {
        // Arrange
        string code = $$"""
            public static class Settings { public const bool Disabled = false; }
            [{{annotation}}]
            public partial struct Sample { }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult result) = Generate(code);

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

        result.Results
            .SelectMany(generator => generator.GeneratedSources)
            .ShouldNotContain(source => source.HintName.Contains(".TypeConverter", StringComparison.Ordinal));
    }

    [Test]
    public void GivenGeneratedAttributesThenTheConverterOptionDefaultsToFalse()
    {
        // Arrange
        const string code = "public sealed class Sample { }";

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type legacy = assembly
            .GetType("Monify.MonifyAttribute")
            .ShouldNotBeNull();

        Type generic = assembly
            .GetType("Monify.MonifyAttribute`1")
            .ShouldNotBeNull()
            .MakeGenericType(typeof(int));

        // Assert
        foreach (Type attribute in new[] { legacy, generic })
        {
            object instance = Activator
                .CreateInstance(attribute, nonPublic: true)
                .ShouldNotBeNull();

            PropertyInfo option = attribute
                .GetProperty("TypeConverter")
                .ShouldNotBeNull();

            option
                .GetValue(instance)
                .ShouldBe(false);
        }
    }

    [Test]
    public void GivenAnOuterOnlyConverterThenEveryDirectCustomConversionIsPreserved()
    {
        // Arrange
        const string code = """
            using System;

            [Monify.Monify<string>(Passthrough = false)]
            public partial struct Inner
            {
                public string Raw => _value;

                public static implicit operator Inner(string value)
                {
                    string normalized = value.Trim();

                    if (normalized == "inner-reject")
                    {
                        throw new ArgumentException("inner");
                    }

                    return new Inner(normalized);
                }

                public static implicit operator string(Inner value)
                {
                    return "I:" + value._value;
                }
            }

            [Monify.Monify<Inner>(Passthrough = false)]
            public partial struct Middle
            {
                public Inner Raw => _value;

                public static implicit operator Middle(Inner value)
                {
                    if (value.Raw == "middle-reject")
                    {
                        throw new ArgumentException("middle");
                    }

                    return new Middle(new Inner("M:" + value.Raw));
                }

                public static implicit operator Inner(Middle value)
                {
                    return new Inner("MO:" + value._value.Raw);
                }
            }

            [Monify.Monify<Middle>(Passthrough = false, TypeConverter = true)]
            public partial struct Outer
            {
                public bool Equals(Inner other)
                {
                    return string.Equals(_value.Raw.Raw, other.Raw, StringComparison.Ordinal);
                }

                public static implicit operator Outer(Middle value)
                {
                    if (value.Raw.Raw == "M:outer-reject")
                    {
                        throw new ArgumentException("outer");
                    }

                    return new Outer(new Middle(new Inner("O:" + value.Raw.Raw)));
                }

                public static implicit operator Middle(Outer value)
                {
                    return new Middle(new Inner("OO:" + value._value.Raw.Raw));
                }
            }
            """;

        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType("Outer")
            .ShouldNotBeNull();

        TypeConverter converter = TypeDescriptor.GetConverter(type);

        // Act
        object restored = converter
            .ConvertFromInvariantString("  seed  ")
            .ShouldNotBeNull();

        string? text = converter.ConvertToInvariantString(restored);

        // Assert
        text.ShouldBe("I:MO:OO:O:M:seed");

        foreach (string name in new[] { "Inner", "Middle" })
        {
            assembly
                .GetType(name)
                .ShouldNotBeNull()
                .GetCustomAttribute<TypeConverterAttribute>()
                .ShouldBeNull();
        }

        foreach (string invalid in new[] { "inner-reject", "middle-reject", "outer-reject" })
        {
            Action act = () => converter.ConvertFromInvariantString(invalid);

            act.ShouldThrow<ArgumentException>();
        }
    }

    [Test]
    public void GivenAGenericParameterNamedLikeTheConverterThenTheWrapperCompilesAndConverts()
    {
        // Arrange
        const string code = """
            [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
            public partial class Sample<ComponentTypeConverter> { }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type type = assembly
            .GetType("Sample`1")
            .ShouldNotBeNull()
            .MakeGenericType(typeof(string));

        TypeConverter converter = TypeDescriptor.GetConverter(type);

        object restored = converter
            .ConvertFromInvariantString(Json)
            .ShouldNotBeNull();

        // Assert
        restored.ShouldBe(Activator.CreateInstance(type, SampleValue));

        converter
            .ConvertToInvariantString(restored)
            .ShouldBe(Json);
    }

    [Test]
    public void GivenDifferentTypesWithTheSameFlattenedNameThenTheirAdaptersRemainDistinct()
    {
        // Arrange
        const string code = """
            using System;
            using System.Text.Json;
            using System.Text.Json.Serialization;

            [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
            [JsonConverter(typeof(ExistingJsonConverter))]
            public partial class A_B<T> { }

            public partial class A
            {
                [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
                [JsonConverter(typeof(ExistingJsonConverter))]
                public partial class B<T> { }
            }

            public sealed class ExistingJsonConverter : JsonConverterFactory
            {
                public override bool CanConvert(Type type) => false;
                public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options) => throw new NotSupportedException();
            }
            """;

        // Act
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type flattened = assembly
            .GetType("A_B`1")
            .ShouldNotBeNull()
            .MakeGenericType(typeof(int));

        Type nested = assembly
            .GetType("A+B`1")
            .ShouldNotBeNull()
            .MakeGenericType(typeof(int));

        TypeConverter first = TypeDescriptor.GetConverter(flattened);
        TypeConverter second = TypeDescriptor.GetConverter(nested);

        // Assert
        first
            .GetType()
            .ShouldNotBe(second.GetType());

        first
            .ConvertFromInvariantString(Json)
            .ShouldBe(Activator.CreateInstance(flattened, SampleValue));

        second
            .ConvertFromInvariantString(Json)
            .ShouldBe(Activator.CreateInstance(nested, SampleValue));
    }

    [Test]
    public void GivenTemporalValuesThenDirectNullableAndNestedConvertersPreserveEveryComponent()
    {
        // Arrange
        const long fractionalTicks = 1234567;

        (string Name, string ValueType, object Value)[] cases =
        [
            ("Date", "System.DateTime", new DateTime(2026, 12, 3, 12, 30, 45, DateTimeKind.Utc).AddTicks(fractionalTicks)),
            ("Date", "System.DateTime", new DateTime(2026, 12, 3, 12, 30, 45, DateTimeKind.Local).AddTicks(fractionalTicks)),
            ("Date", "System.DateTime", new DateTime(2026, 12, 3, 12, 30, 45, DateTimeKind.Unspecified).AddTicks(fractionalTicks)),
            ("Offset", "System.DateTimeOffset", new DateTimeOffset(2026, 12, 3, 12, 30, 45, TimeSpan.FromMinutes(150)).AddTicks(fractionalTicks)),
            ("Clock", "System.TimeOnly", new TimeOnly(12, 30, 45).Add(TimeSpan.FromTicks(fractionalTicks))),
            ("Calendar", "System.DateOnly", new DateOnly(2026, 12, 3)),
            ("Duration", "System.TimeSpan", new TimeSpan(2, 3, 4, 5).Add(TimeSpan.FromTicks(fractionalTicks))),
        ];

        string declarations = string.Join(
            Environment.NewLine,
            cases
                .DistinctBy(sample => sample.Name)
                .Select(sample => $$"""
                    [Monify.Monify<{{sample.ValueType}}>(Passthrough = false, TypeConverter = true)]
                    public partial struct Direct{{sample.Name}} { }
                    [Monify.Monify<{{sample.ValueType}}?>(Passthrough = false, TypeConverter = true)]
                    public partial struct Optional{{sample.Name}} { }
                    [Monify.Monify<{{sample.ValueType}}>(Passthrough = false)]
                    public partial struct Inner{{sample.Name}} { }
                    [Monify.Monify<Inner{{sample.Name}}>(Passthrough = false, TypeConverter = true)]
                    public partial struct Nested{{sample.Name}} { }
                    """));

        (Assembly assembly, GeneratorDriverRunResult _) = Generate(declarations);

        // Act & Assert
        foreach ((string Name, string ValueType, object Value) sample in cases)
        {
            string expectedText = FormatTemporalValue(sample.Value);

            foreach (string prefix in new[] { "Direct", "Optional", "Nested" })
            {
                Type type = assembly
                    .GetType(prefix + sample.Name)
                    .ShouldNotBeNull();

                TypeConverter converter = TypeDescriptor.GetConverter(type);

                object restored = converter
                    .ConvertFromInvariantString(expectedText)
                    .ShouldNotBeNull();

                object scalar = UnwrapScalar(restored, assembly)
                    .ShouldNotBeNull();

                AssertTemporalValue(scalar, sample.Value);

                converter
                    .ConvertToInvariantString(restored)
                    .ShouldBe(expectedText);
            }
        }
    }

    [Test]
    public void GivenInstanceDescriptorsThenConvertersRejectBothDirections()
    {
        // Arrange
        const string code = """
            [Monify.Monify<System.DateTime>(Passthrough = false, TypeConverter = true)]
            public partial struct Sample { }
            [Monify.Monify<System.DateTime>(Passthrough = false, TypeConverter = true)]
            public partial class Generic<T> { }
            """;

        var date = new DateTime(2026, 12, 3);

        ConstructorInfo constructor = typeof(DateTime)
            .GetConstructor([typeof(long)])
            .ShouldNotBeNull();

        var descriptor = new InstanceDescriptor(constructor, new object[] { date.Ticks });
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        // Act & Assert
        foreach (string name in new[] { "Sample", "Generic`1" })
        {
            Type type = assembly
                .GetType(name)
                .ShouldNotBeNull();

            if (type.IsGenericTypeDefinition)
            {
                type = type.MakeGenericType(typeof(int));
            }

            object instance = Activator
                .CreateInstance(type, date)
                .ShouldNotBeNull();

            TypeConverter converter = TypeDescriptor.GetConverter(type);

            converter
                .CanConvertFrom(typeof(InstanceDescriptor))
                .ShouldBeFalse();

            converter
                .CanConvertTo(typeof(InstanceDescriptor))
                .ShouldBeFalse();

            Action read = () => converter.ConvertFrom(descriptor);
            Action write = () => converter.ConvertTo(instance, typeof(InstanceDescriptor));

            read.ShouldThrow<NotSupportedException>();
            write.ShouldThrow<NotSupportedException>();
        }
    }

    private static void AssertTemporalValue(object actual, object expected)
    {
        switch (expected)
        {
            case DateTime date:
                var actualDate = (DateTime)actual;
                actualDate.Ticks.ShouldBe(date.Ticks);
                actualDate.Kind.ShouldBe(date.Kind);
                break;
            case DateTimeOffset offset:
                var actualOffset = (DateTimeOffset)actual;
                actualOffset.Ticks.ShouldBe(offset.Ticks);
                actualOffset.Offset.ShouldBe(offset.Offset);
                break;
            case TimeOnly time:
                var actualTime = (TimeOnly)actual;
                actualTime.Ticks.ShouldBe(time.Ticks);
                break;
            case DateOnly calendar:
                var actualCalendar = (DateOnly)actual;
                actualCalendar.DayNumber.ShouldBe(calendar.DayNumber);
                break;
            case TimeSpan duration:
                var actualDuration = (TimeSpan)actual;
                actualDuration.Ticks.ShouldBe(duration.Ticks);
                break;
        }
    }

    private static string FormatTemporalValue(object value)
    {
        return value switch
        {
            DateTime date => date.ToString("O", CultureInfo.InvariantCulture),
            DateTimeOffset offset => offset.ToString("O", CultureInfo.InvariantCulture),
            DateOnly date => date.ToString("O", CultureInfo.InvariantCulture),
            TimeOnly time => time.ToString("O", CultureInfo.InvariantCulture),
            TimeSpan duration => duration.ToString("c", CultureInfo.InvariantCulture),
            _ => throw new ArgumentException(nameof(value)),
        };
    }

    private static object? UnwrapScalar(object instance, Assembly assembly)
    {
        object? value = instance;

        while (value is not null)
        {
            Type type = value.GetType();

            if (type.Assembly != assembly)
            {
                break;
            }

            FieldInfo field = type
                .GetField("_value", BindingFlags.Instance | BindingFlags.NonPublic)
                .ShouldNotBeNull();

            value = field.GetValue(value);
        }

        return value;
    }
}
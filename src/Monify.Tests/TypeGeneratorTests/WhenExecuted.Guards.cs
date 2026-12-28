namespace Monify.TypeGeneratorTests;

using System.ComponentModel;
using System.Reflection;
using Microsoft.CodeAnalysis;

public sealed partial class WhenExecuted
{
    [Test]
    [Arguments("_ = missing + new Sample(1)", "left", "The left operand cannot be null.")]
    [Arguments("_ = new Sample(1) + missing", "right", "The right operand cannot be null.")]
    [Arguments("_ = -missing", "subject", "The subject cannot be null.")]
    [Arguments("missing++", "subject", "The subject cannot be null.")]
    [Arguments("_ = Monify.Internal.HashCode.Combine(null)", "values", "The array of values to combine cannot be null.")]
    [Arguments("_ = (int)missing", "subject", "The subject cannot be null.")]
    [Arguments("_ = (string)(Wrapper)null", "subject", "The subject cannot be null.")]
    [Arguments("_ = TypeDescriptor.GetConverter(typeof(Sample)).ConvertTo(missing, null)", "destinationType", "The destination type cannot be null.")]
    public void GivenNullArgumentThenGeneratedCodeReportsTheParameterAndMessage(string operation, string parameter, string message)
    {
        // Arrange
        string code = $$"""
            using System.ComponentModel;

            [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
            public partial class Sample { }

            public struct Value
            {
                public static explicit operator string(Value value) => string.Empty;
            }

            [Monify.Monify<Value>(Passthrough = false)]
            public partial class Wrapper { }

            public static class Operations
            {
                public static void Run()
                {
                    Sample missing = null;
                    {{operation}};
                }
            }
            """;

        Action act = CompileOperation(code);

        // Act & Assert
        GuardAssertions.Null(act, parameter, message);
    }

    [Test]
    [Arguments("_ = new Sample_1JsonConverterFactory().CanConvert(null)", "typeToConvert", "The type to convert cannot be null.")]
    [Arguments("_ = new Sample_1JsonConverterFactory().CreateConverter(null, null)", "typeToConvert", "The type to convert cannot be null.")]
    [Arguments("new Sample<int>.Converter().Write(null, new Sample<int>(1), null)", "writer", "The JSON writer cannot be null.")]
    [Arguments("new Sample<int>.Converter().Write(writer, null, null)", "value", "The value to serialize cannot be null.")]
    public void GivenNullConverterArgumentThenGeneratedCodeReportsTheParameterAndMessage(string operation, string parameter, string message)
    {
        // Arrange
        string code = $$"""
            using System.IO;
            using System.Text.Json;

            [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
            public partial class Sample<T> { }

            public static class Operations
            {
                public static void Run()
                {
                    using var writer = new Utf8JsonWriter(Stream.Null);
                    {{operation}};
                }
            }
            """;

        Action act = CompileOperation(code);

        // Act & Assert
        GuardAssertions.Null(act, parameter, message);
    }

    [Test]
    public void GivenNullWrapperTypeThenTheGeneratedConverterAdapterRejectsIt()
    {
        // Arrange
        const string code = """
            [Monify.Monify<int>(Passthrough = false, TypeConverter = true)]
            public partial class Sample<T> { }
            """;

        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        Type wrapper = assembly
            .GetType("Sample`1")
            .ShouldNotBeNull()
            .MakeGenericType(typeof(int));

        ConstructorInfo constructor = TypeDescriptor
            .GetConverter(wrapper)
            .GetType()
            .GetConstructor([typeof(Type)])
            .ShouldNotBeNull();

        // Act
        Action act = () => constructor.Invoke(BindingFlags.DoNotWrapExceptions, default, [default], default);

        // Assert
        GuardAssertions.Null(act, "type", "The type of the wrapper cannot be null.");
    }

    private static Action CompileOperation(string code)
    {
        (Assembly assembly, GeneratorDriverRunResult _) = Generate(code);

        return assembly
            .GetType("Operations")
            .ShouldNotBeNull()
            .GetMethod("Run")
            .ShouldNotBeNull()
            .CreateDelegate<Action>();
    }
}
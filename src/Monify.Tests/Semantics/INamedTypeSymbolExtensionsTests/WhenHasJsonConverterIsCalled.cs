namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Monify.Semantics;
using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasJsonConverterIsCalled
{
    private const string Declarations = """
        using System;
        using System.Text.Json.Serialization;
        using ConverterAttribute = System.Text.Json.Serialization.JsonConverterAttribute;

        namespace Sample
        {
            [JsonConverter(typeof(object))]
            public sealed class Decorated { }

            [ConverterAttribute(typeof(object))]
            public sealed class Aliased { }

            [CustomJsonConverter]
            public sealed class Derived { }

            public sealed class Plain { }

            public sealed class CustomJsonConverterAttribute : JsonConverterAttribute { }
        }

        namespace Other
        {
            [AttributeUsage(AttributeTargets.Class)]
            public sealed class JsonConverterAttribute : Attribute { }

            [JsonConverter]
            public sealed class Decorated { }
        }
        """;

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.HasJsonConverter(default!);

        // Act & Assert
        GuardAssertions.Null(act, "subject", HasJsonConverterSubjectRequired);
    }

    [Test]
    [Arguments("Sample.Decorated")]
    [Arguments("Sample.Aliased")]
    [Arguments("Sample.Derived")]
    public void GivenJsonConverterAttributeThenTrueIsReturned(string typeName)
    {
        // Arrange
        CSharpCompilation compilation = JsonCompilation.Create(Declarations);
        INamedTypeSymbol subject = compilation
            .GetTypeByMetadataName(typeName)
            .ShouldNotBeNull();

        // Act
        bool result = subject.HasJsonConverter();

        // Assert
        result.ShouldBeTrue();
    }

    [Test]
    [Arguments("Sample.Plain")]
    [Arguments("Other.Decorated")]
    public void GivenNoJsonConverterAttributeThenFalseIsReturned(string typeName)
    {
        // Arrange
        CSharpCompilation compilation = JsonCompilation.Create(Declarations);
        INamedTypeSymbol subject = compilation
            .GetTypeByMetadataName(typeName)
            .ShouldNotBeNull();

        // Act
        bool result = subject.HasJsonConverter();

        // Assert
        result.ShouldBeFalse();
    }
}
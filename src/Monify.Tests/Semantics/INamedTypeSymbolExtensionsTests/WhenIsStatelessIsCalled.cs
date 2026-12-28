namespace Monify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenIsStatelessIsCalled
{
    [Test]
    [Arguments("private readonly int _value;", true, true)]
    [Arguments("private readonly int _value; private readonly int _extra;", false, true)]
    [Arguments("private readonly int _value; public int Extra { get; }", false, true)]
    [Arguments("private readonly int? _value;", false, false)]
    [Arguments("private readonly int _extra;", false, false)]
    [Arguments("public static readonly int Shared;", true, false)]
    public void GivenDeclaredFieldsThenOnlyTheEncapsulatedValueIsExempt(string members, bool expectedStateless, bool expectedField)
    {
        // Arrange
        SyntaxTree tree = CSharpSyntaxTree.ParseText($"class Wrapper {{ {members} }}");
        Compilation compilation = GuardInputs.Compilation.AddSyntaxTrees(tree);
        INamedTypeSymbol wrapper = compilation
            .GetTypeByMetadataName("Wrapper")
            .ShouldNotBeNull();
        INamedTypeSymbol value = compilation.GetSpecialType(SpecialType.System_Int32);

        // Act
        bool stateless = wrapper.IsStateless(value, out bool hasField);

        // Assert
        stateless.ShouldBe(expectedStateless);
        hasField.ShouldBe(expectedField);
    }

    [Test]
    public void GivenNullSubjectThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsStateless(default!, GuardInputs.Symbol, out _);

        // Act & Assert
        GuardAssertions.Null(act, "subject", IsStatelessSubjectRequired);
    }

    [Test]
    public void GivenNullValueThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => INamedTypeSymbolExtensions.IsStateless(GuardInputs.Symbol, default!, out _);

        // Act & Assert
        GuardAssertions.Null(act, "value", IsStatelessValueRequired);
    }
}
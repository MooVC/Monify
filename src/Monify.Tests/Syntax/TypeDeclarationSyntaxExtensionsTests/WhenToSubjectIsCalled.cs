namespace Monify.Syntax.TypeDeclarationSyntaxExtensionsTests;

using Microsoft.CodeAnalysis.CSharp;
using Monify.Semantics;
using static Monify.Syntax.TypeDeclarationSyntaxExtensions_Resources;

public sealed class WhenToSubjectIsCalled
{
    [Test]
    public void GivenNullSyntaxThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => TypeDeclarationSyntaxExtensions.ToSubject(default!, GuardInputs.Compilation, default);

        // Act & Assert
        GuardAssertions.Null(act, "syntax", ToSubjectSyntaxRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => TypeDeclarationSyntaxExtensions.ToSubject(SyntaxFactory.ClassDeclaration("Sample"), default!, default);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", ToSubjectCompilationRequired);
    }
}
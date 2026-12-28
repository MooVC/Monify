namespace Monify.Syntax.TypeDeclarationSyntaxExtensionsTests;

using Microsoft.CodeAnalysis.CSharp;
using Monify.Semantics;

public sealed class WhenToSubjectIsCalled
{
    [Test]
    public void GivenNullSyntaxThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => TypeDeclarationSyntaxExtensions.ToSubject(null!, GuardInputs.Compilation, default);

        // Act & Assert
        GuardAssertions.Null(act, "syntax", TypeDeclarationSyntaxExtensions_ToSubject_Resources.ToSubjectSyntaxRequired);
    }

    [Test]
    public void GivenNullCompilationThenArgumentIsRejected()
    {
        // Arrange
        Action act = () => TypeDeclarationSyntaxExtensions.ToSubject(SyntaxFactory.ClassDeclaration("Sample"), null!, default);

        // Act & Assert
        GuardAssertions.Null(act, "compilation", TypeDeclarationSyntaxExtensions_ToSubject_Resources.ToSubjectCompilationRequired);
    }
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace GObject.Integration.SourceAnalyzer;

internal sealed class GirCore1006 : Rule
{
    public static SyntaxKind SyntaxKind => SyntaxKind.ClassDeclaration;

    public static DiagnosticDescriptor DiagnosticDescriptor { get; } = new(
        id: "GirCore1006",
        title: "GObject subclass may not derive from a GObject type",
        messageFormat: "GObject subclass may not derive from a GObject type. Use [Subclass<T>] attribute instead.",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        helpLinkUri: DiagnosticLink.Create(1006)
    );

    public static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var classDeclarationSyntax = (ClassDeclarationSyntax) context.Node;
        if (classDeclarationSyntax.BaseList is not BaseListSyntax baseList)
            return;

        SemanticModel model = context.SemanticModel;
        INamedTypeSymbol? gobject = model.Compilation.GetTypeByMetadataName("GObject.Object");
        if (gobject is null)
            // GObject assembly not available.
            return;

        // TODO: check if base list contains any GObject-derived types.
        foreach (BaseTypeSyntax type in baseList.Types)
        {
            TypeInfo typeInfo = model.GetTypeInfo(type.Type);
            if (DerivesFrom(typeInfo.Type, gobject))
            {
                var diagnostic = Diagnostic.Create(DiagnosticDescriptor, classDeclarationSyntax.GetLocation());
                context.ReportDiagnostic(diagnostic);
            }
        }
    }

    /// <summary>
    /// Check if symbol is or derives from baseType.
    /// </summary>
    private static bool DerivesFrom(ITypeSymbol? type, ITypeSymbol baseType)
    {
        for (ITypeSymbol? s = type; s is not null; s = s.BaseType)
            if (SymbolEqualityComparer.Default.Equals(s, baseType))
                return true;
        return false;
    }
}

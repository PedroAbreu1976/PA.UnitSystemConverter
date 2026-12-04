using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using PA.UnitSystemConverter.Creators;
using PA.UnitSystemConverter.Extensions;
using PA.UnitSystemConverter.Models;
using PA.UnitSystemConverter.Writers;
using System.Collections.Immutable;

namespace PA.UnitSystemConverter;

[Generator]
public class RecordConverterGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.SyntaxProvider.CreateSyntaxProvider(
            predicate: static (s, _) => s is RecordDeclarationSyntax,
            transform: static (ctx, _) => (RecordDeclarationSyntax)ctx.Node)
            .Where(x => x is not null);

        var compilation = context.CompilationProvider.Combine(provider.Collect());

        context.RegisterSourceOutput(compilation, Execute);
    }

    private static void Execute(SourceProductionContext context, (Compilation Left, ImmutableArray<RecordDeclarationSyntax> Right) tuple)
    {
        var classDefs = tuple.GetConvertibleClassDefs();

        foreach (var classDef in classDefs)
        {
            context.CreateConvertibleClass(classDef);
        }
    }
}
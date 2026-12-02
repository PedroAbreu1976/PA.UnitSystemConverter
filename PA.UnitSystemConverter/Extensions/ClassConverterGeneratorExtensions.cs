using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using PA.UnitSystemConverter.Models;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace PA.UnitSystemConverter.Extensions;

internal static class ClassConverterGeneratorExtensions
{
    internal static IEnumerable<ClassDef> GetConvertibleClassDefs(this (Compilation Left, ImmutableArray<ClassDeclarationSyntax> Right) tuple)
    {
        return tuple.Right
            .Select(x => tuple.Left.GetClass(x))
            .Where(x => x.HasAttribute(TypeNameConstants.ConvertibleAttribute));
    }

    internal static IEnumerable<ClassDef> GetConvertibleClassDefs(this (Compilation Left, ImmutableArray<RecordDeclarationSyntax> Right) tuple)
    {
        return tuple.Right
            .Select(x => tuple.Left.GetClass(x))
            .Where(x => x.HasAttribute(TypeNameConstants.ConvertibleAttribute));
    }
}

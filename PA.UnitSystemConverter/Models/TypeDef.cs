using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Models;

internal abstract record TypeDef
{
    public TypeDef(INamedTypeSymbol symbol)
    {
        if (symbol == null) throw new ArgumentNullException(nameof(symbol));
        Name = symbol.Name;
        FullName = symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        Namespace = symbol.ContainingNamespace?.ToDisplayString();

        Interfaces = LazyLoader<InterfaceDef>.Create(() => symbol.AllInterfaces.Select(x => new InterfaceDef(x)));
        MethodDefs = LazyLoader<MethodDef>.Create(() => symbol.GetMembers()
                .OfType<IMethodSymbol>()
                .Where(m => m.MethodKind == MethodKind.Ordinary)
                .Select(m => new MethodDef(this, m)));
        ConstructorDefs = LazyLoader<MethodDef>.Create(() => symbol.InstanceConstructors
                .Select(m => new MethodDef(this, m)));
        Properties = LazyLoader<PropertyDef>.Create(() => symbol.GetMembers()
                .OfType<IPropertySymbol>()
                .Select(p => new PropertyDef(p)));
        Fields = LazyLoader<FieldDef>.Create(() => symbol.GetMembers()
            .OfType<IFieldSymbol>()
            .Select(x => new FieldDef(x)));
        Attributes = LazyLoader<AttributeDef>.Create(() => symbol.GetAttributes().Select(x => new AttributeDef(x)));
    }

    public string Name { get; }
    public string FullName { get; }
    public string Namespace { get; }
    public IEnumerable<MethodDef> MethodDefs { get; }
    public IEnumerable<MethodDef> ConstructorDefs { get; }
    public IEnumerable<PropertyDef> Properties { get; }
    public IEnumerable<InterfaceDef> Interfaces { get; }

    public IEnumerable<AttributeDef> Attributes { get; }
    public IEnumerable<FieldDef> Fields { get; } 
}

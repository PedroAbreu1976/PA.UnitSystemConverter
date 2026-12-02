using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace PA.UnitSystemConverter.Models;

internal class FieldDef
{
    public FieldDef(IFieldSymbol fieldSymbol)
    {
        Name = fieldSymbol.Name;
        IsConstant = fieldSymbol.IsConst;
        IsStatic = fieldSymbol.IsStatic;
    }

    public string Name { get; }
    public bool IsConstant { get; }
    public bool IsStatic { get; }
}

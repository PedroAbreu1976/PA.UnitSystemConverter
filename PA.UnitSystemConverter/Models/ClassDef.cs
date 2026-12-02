using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Models
{
    internal record ClassDef : TypeDef
    {
        public ClassDef(INamedTypeSymbol symbol)
            :base(symbol)
        {
            IsRecord = symbol.IsRecord;
        }

        public bool IsRecord { get; }
    }
}

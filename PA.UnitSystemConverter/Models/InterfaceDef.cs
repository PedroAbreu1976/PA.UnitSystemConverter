using Microsoft.CodeAnalysis;
using System.Dynamic;

namespace PA.UnitSystemConverter.Models
{
    internal record InterfaceDef : TypeDef
    {
        public InterfaceDef(INamedTypeSymbol symbol)
            :base(symbol)
        {
        }
    }
}

using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Models
{
    internal class PropertyDef
    {
        public PropertyDef(IPropertySymbol propertySymbol)
        {
            if (propertySymbol == null) throw new ArgumentNullException(nameof(propertySymbol));
            Name = propertySymbol.Name;
            TypeFullName = propertySymbol.Type?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            HasGetter = propertySymbol.GetMethod != null;
            HasSetter = propertySymbol.SetMethod != null;
            Attributes = propertySymbol.GetAttributes().Select(x => new AttributeDef(x));
        } 
        
        public string Name { get; }   
        public string TypeFullName { get; }
        public bool HasGetter { get; }
        public bool HasSetter { get; }
        public IEnumerable<AttributeDef> Attributes { get; }
    }
}

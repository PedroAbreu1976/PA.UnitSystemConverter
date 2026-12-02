using PA.UnitSystemConverter.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace PA.UnitSystemConverter.Extensions
{
    internal static class PropertyDefExtensions
    {
        public static bool HasAttribute(this PropertyDef propertyDef, string attributeFullName) =>
            propertyDef.Attributes.Any(x => x.FullName == attributeFullName);
    }
}

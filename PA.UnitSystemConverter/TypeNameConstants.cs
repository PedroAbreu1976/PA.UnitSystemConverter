using Microsoft.CodeAnalysis.CSharp.Syntax;
using PA.UnitSystemConverter.Core;
using System.Globalization;

namespace PA.UnitSystemConverter;

internal static class TypeNameConstants
{
    private const string GlobalPrefix = "global::";
    internal const string CoreNamespace = $"{GlobalPrefix}PA.UnitSystemConverter.Core";
    internal const string CoreExtensionsNamespace = $"{CoreNamespace}.Extensions";
    internal const string ConvertibleAttribute = $"{CoreNamespace}.ConvertibleAttribute";
    internal const string ConvertibleValueAttribute = $"{CoreNamespace}.ConvertibleValueAttribute";
    internal const string ConvertibleValueCollectionAttribute = $"{CoreNamespace}.ConvertibleValueCollectionAttribute";
    internal const string ConvertibleCollectionAttribute = $"{CoreNamespace}.ConvertibleCollectionAttribute";
    internal const string ConvertiblePropertyAttribute = $"{CoreNamespace}.ConvertiblePropertyAttribute";
    internal const string ConvertibleInterface = $"{CoreNamespace}.IConvertible";
    internal const string ConvertibleClassInterface = $"{CoreNamespace}.IConvertibleClass";
    internal const string ConvertibleRecordInterface = $"{CoreNamespace}.IConvertibleRecord";
    internal const string UnitSystemStatus = $"{CoreNamespace}.UnitSystemStatus";
    internal const string UnitInfo = $"{CoreNamespace}.UnitInfo";
    internal const string UnitSystem = $"{CoreNamespace}.UnitSystem";
    internal const string TypeCasterAttribute = $"{CoreNamespace}.TypeCasterAttribute";
}

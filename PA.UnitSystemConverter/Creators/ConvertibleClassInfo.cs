using Microsoft.CodeAnalysis.CSharp.Syntax;
using PA.UnitSystemConverter.Models;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Creators;

internal class ConvertibleClassInfo
{
    public ConvertibleClassInfo(ClassDef classDef)
    {
        Name = classDef.Name;
        FullName = classDef.FullName;
        IsRecord = classDef.IsRecord;

        var convertibleAttribute = classDef.Attributes
            .FirstOrDefault(x => x.FullName == TypeNameConstants.ConvertibleAttribute);
        var argument = convertibleAttribute.Arguments.FirstOrDefault();
        DefaultUnitSystem = argument?.Value.ToString() ?? "0";

        var properties = classDef.Properties
            .Select(x => new PropertyInfo(x, DefaultUnitSystem))
            .Where(x => x.IsConvertible);
        var parameters = classDef.IsRecord
            ? classDef.ConstructorDefs
                .FirstOrDefault()?
                .Parameters
                .Select(x => new PropertyInfo(x, DefaultUnitSystem))
                .Where(x => x.IsConvertible)
            : Enumerable.Empty<PropertyInfo>();

        Properties = [.. properties, .. parameters];


        Converters = Properties
            .Where(x => x.HasConverter)
            .Select(x => (x.ConversionTypeInfo.TypeFullName, x.ConversionTypeInfo.FieldName))
            .Distinct();

        TypeCasters = Properties
            .Where(x => x.HasTypeCaster)
            .Select(x => (x.TypeCasterInfo.TypeFullName, x.TypeCasterInfo.FieldName))
            .Distinct();

        CollectionTypeCasters = Properties
            .Where(x => x.HasCollectionCaster)
            .Select(x => (x.CollectionCasterInfo.TypeFullName, x.CollectionCasterInfo.FieldName))
            .Distinct();
    }

    public string Name { get; }
    public string FullName { get; }
    public bool IsRecord { get; }
    public string DefaultUnitSystem { get; }
    public IEnumerable<PropertyInfo> Properties { get; }
    public IEnumerable<(string TypeFullName, string FieldName)> Converters { get; }
    public IEnumerable<(string TypeFullName, string FieldName)> TypeCasters { get; }
    public IEnumerable<(string TypeFullName, string FieldName)> CollectionTypeCasters { get; }
}

internal class PropertyInfo
{
    public PropertyInfo(PropertyDef propertyDef, string defaultUnitSystem)
        : this(propertyDef.TypeFullName, propertyDef.Name, propertyDef.Attributes, defaultUnitSystem)
    {
    }

    public PropertyInfo(ParameterDef parameterDef, string defaultUnitSystem)
        : this(parameterDef.TypeFullName, parameterDef.Name, parameterDef.Attributes, defaultUnitSystem)
    {
    }

    private PropertyInfo(string typeFullName, string name, IEnumerable<AttributeDef> attributes, string defaultUnitSystem)
    {
        PropertyType = typeFullName;
        PropertyName = name;

        var valueCollectionAttribute = attributes
            .FirstOrDefault(x => x.FullName.StartsWith($"{TypeNameConstants.ConvertibleValueCollectionAttribute}<"));
        var valueAttribute = attributes
            .FirstOrDefault(x => x.FullName.StartsWith($"{TypeNameConstants.ConvertibleValueAttribute}<"));
        var collectionAttribute = attributes
            .FirstOrDefault(x => x.
                FullName == TypeNameConstants.ConvertibleCollectionAttribute ||
                x.FullName.StartsWith($"{TypeNameConstants.ConvertibleCollectionAttribute}<"));
        var typeCasterAttribute = attributes
            .FirstOrDefault(x => x.FullName.StartsWith($"{TypeNameConstants.TypeCasterAttribute}<"));
        var collectionCasterAttribute = attributes
            .FirstOrDefault(x => x.FullName.StartsWith($"{TypeNameConstants.CollectionTypeCasterAttribute}<"));

        var collectionTypeCaster = collectionCasterAttribute?.Generics?.FirstOrDefault();


        var propertyAttribute = attributes
            .FirstOrDefault(x => 
                x.FullName == TypeNameConstants.ConvertiblePropertyAttribute ||
                x.FullName.StartsWith($"{TypeNameConstants.ConvertiblePropertyAttribute}<"));

        var typeCaster = typeCasterAttribute?.Generics.FirstOrDefault();



        IsValueCollection = valueCollectionAttribute != null;
        IsValue = valueAttribute != null;
        IsCollection = collectionAttribute != null;
        IsProperty = propertyAttribute != null;
        IsConvertible = IsValueCollection || IsValue || IsCollection || IsProperty;
        
        HasTypeCaster = typeCaster != null;
        TypeCasterInfo = HasTypeCaster 
            ? new FieldInfo(typeCaster.FullName, typeCaster.Name) 
            : null;

        HasCollectionCaster = collectionTypeCaster != null;
        CollectionCasterInfo = HasCollectionCaster 
            ? new FieldInfo(collectionTypeCaster.FullName, collectionTypeCaster.Name) 
            : null;
        

        if (IsValue || IsValueCollection)
        {
            var generic = IsValue
                ?valueAttribute.Generics.FirstOrDefault()
                :valueCollectionAttribute.Generics.FirstOrDefault();
            var argument = IsValue
                ?valueAttribute.Arguments.FirstOrDefault()
                :valueCollectionAttribute.Arguments.FirstOrDefault();
            ConversionTypeInfo = new FieldInfo(generic.FullName, generic.Name);
            HasUnitSystemArgument = argument != null;
            DefaultUnitSystem = argument?.Value.ToString() ?? defaultUnitSystem;
            DefaultUnitSystemName = DefaultUnitSystem == "1" ? "Imperial" : "Metric";
            HasConverter = true;
        }
    }

    public bool HasUnitSystemArgument { get; }

    public bool IsValueCollection { get; }
    public bool IsCollection { get; }
    public bool IsValue { get; }
    public bool IsProperty { get; }
    public bool HasConverter { get; }

    public bool HasTypeCaster { get; }
    public FieldInfo TypeCasterInfo { get; }

    public bool HasCollectionCaster { get; }
    public FieldInfo CollectionCasterInfo { get; }
    //public string CollectionCasterFullName { get; }
    //public string CollectionCasterName { get; }

    public FieldInfo ConversionTypeInfo { get; }
    //public string ConversionTypeFullName { get;  }
    //public string ConversionTypeName { get; }
 
    public string DefaultUnitSystem { get;  }
    public string PropertyName { get;  }
    public string PropertyType { get;  }
    public bool IsConvertible { get; }
    public string DefaultUnitSystemName { get; }

    public class FieldInfo
    {
        public FieldInfo(string typeFullName, string typeName)
        {
            TypeFullName = typeFullName;
            FieldName = $"_{typeName.Replace("<", "_").Replace(">", "")}";
        }
        public bool HasCaster { get; }
        public string TypeFullName { get; }
        public string FieldName { get; }
    }
}






using Microsoft.CodeAnalysis.CSharp.Syntax;
using PA.UnitSystemConverter.Models;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter;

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
            .Select(x => (x.ConversionTypeFullName, x.ConversionTypeName))
            .Distinct();

        TypeCasters = Properties
            .Where(x => x.HasTypeCaster)
            .Select(x => (x.TypeCasterFullName, x.TypeCasterName))
            .Distinct();

        CollectionTypeCasters = Properties
            .Where(x => x.HasCollectionCaster)
            .Select(x => (x.CollectionCasterFullName, x.CollectionCasterName))
            .Distinct();
    }

    public string Name { get; }
    public string FullName { get; }
    public bool IsRecord { get; }
    public string DefaultUnitSystem { get; }
    public IEnumerable<PropertyInfo> Properties { get; }
    public IEnumerable<(string FullName, string Name)> Converters { get; }
    public IEnumerable<(string FullName, string Name)> TypeCasters { get; }
    public IEnumerable<(string FullName, string Name)> CollectionTypeCasters { get; }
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

        var collectionAttributeGenerics = collectionAttribute?.Generics?.ToArray() ?? [];
        var collectionAttributeCollectionTypeCaster = collectionAttributeGenerics.Length >0
            ? collectionAttributeGenerics[0]
            : null;
        var collectionAttributeTypeCaster = collectionAttributeGenerics.Length >1
            ? collectionAttributeGenerics[1]
            : null;

        var propertyAttribute = attributes
            .FirstOrDefault(x => 
                x.FullName == TypeNameConstants.ConvertiblePropertyAttribute ||
                x.FullName.StartsWith($"{TypeNameConstants.ConvertiblePropertyAttribute}<"));
        var propertyAttributeTypeCaster = propertyAttribute?.Generics
            .FirstOrDefault();

        var typeCaster = propertyAttributeTypeCaster ?? collectionAttributeTypeCaster;



        IsValueCollection = valueCollectionAttribute != null;
        IsValue = valueAttribute != null;
        IsCollection = collectionAttribute != null;
        IsProperty = propertyAttribute != null;
        IsConvertible = IsValueCollection || IsValue || IsCollection || IsProperty;
        
        TypeCasterFullName = typeCaster?.FullName;
        TypeCasterName = typeCaster?.Name;
        HasTypeCaster = !string.IsNullOrWhiteSpace(TypeCasterName);

        CollectionCasterFullName = collectionAttributeCollectionTypeCaster?.FullName;
        CollectionCasterName = collectionAttributeCollectionTypeCaster?.Name;
        HasCollectionCaster = !string.IsNullOrWhiteSpace(CollectionCasterName);

        if (IsValue || IsValueCollection)
        {
            var generic = IsValue
                ?valueAttribute.Generics.FirstOrDefault()
                :valueCollectionAttribute.Generics.FirstOrDefault();
            var argument = IsValue
                ?valueAttribute.Arguments.FirstOrDefault()
                :valueCollectionAttribute.Arguments.FirstOrDefault();
            ConversionTypeFullName = generic.FullName;
            ConversionTypeName = generic.Name;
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
    public string TypeCasterFullName { get; }
    public string TypeCasterName { get; }

    public bool HasCollectionCaster { get; }
    public string CollectionCasterFullName { get; }
    public string CollectionCasterName { get; }

    public string ConversionTypeFullName { get;  }
    public string ConversionTypeName { get; }
 
    public string DefaultUnitSystem { get;  }
    public string PropertyName { get;  }
    public string PropertyType { get;  }
    public bool IsConvertible { get; }
    public string DefaultUnitSystemName { get; }
}





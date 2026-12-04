using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using PA.UnitSystemConverter.Extensions;
using PA.UnitSystemConverter.Models;
using PA.UnitSystemConverter.Writers;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter;

internal static class ConvertibleClassCreator
{
    internal static void CreateConvertibleClass(this SourceProductionContext context, ClassDef classDef)
    {
        var fileWriter = CreateFileWriter(classDef);
        context.AddSource($"{classDef.Name}.partial.convertible.g.cs", fileWriter.ToString());
    }

    private static FileWriter CreateFileWriter(ClassDef classDef) =>
        new FileWriter
        {
            Namespace = classDef.Namespace,
            Usings = [TypeNameConstants.CoreNamespace, TypeNameConstants.CoreExtensionsNamespace],
            TypeWriters =
            [
                classDef.CreateClassWriter(),
            ]
        };

    private static ClassWriter CreateClassWriter(this ClassDef classDef)
    {
        var info = new ConvertibleClassInfo(classDef);

        var allFields = info.GetFieldWriters();
        var methodWriters = info.GetMethodWriters();
        var convertibleInterface = info.IsRecord
            ? $"{TypeNameConstants.ConvertibleRecordInterface}<{classDef.Name}>"
            : $"{TypeNameConstants.ConvertibleClassInterface}<{classDef.Name}>";

        return new ClassWriter
        {
            Name = classDef.Name,
            IsRecord = classDef.IsRecord,
            IsPartial = true,
            Interfaces = [convertibleInterface],
            Comments = info.DefaultUnitSystem,
            MethodWriters = methodWriters,
            FieldWriters = allFields
        };
    }

    private static IEnumerable<ClassMethodWriter> GetMethodWriters(this ConvertibleClassInfo classInfo)
    {
        var getUnitSystemStatusMethod = new ClassMethodWriter
        {
            Name = "GetUnitSystemStatus",
            ReturnType = TypeNameConstants.UnitSystemStatus,
            Body = "return _UnitSystemStatus;"
        };
        var unitInfoMethods = classInfo.Properties
                    .Where(x => x.HasConverter)
                    .Select(x => new ClassMethodWriter
                    {
                        Name = $"Get{x.PropertyName}Units",
                        ReturnType = TypeNameConstants.UnitInfo,
                        Body = $"return _{x.PropertyName}Units;",
                    });

        return
        [
            getUnitSystemStatusMethod,
            .. unitInfoMethods,
            classInfo.CreateToMetricMethod(),
            classInfo.CreateToImperialMethod(),
            classInfo.CreateToOriginalMethod()
        ];
    }

    private static IEnumerable<FieldWriter> GetFieldWriters(this ConvertibleClassInfo classInfo)
    {
        var converterFields = classInfo.Converters
            .Select(x => new FieldWriter
            {
                Name = $"_{x.Name}",
                TypeName = x.FullName,
                Value = $"ConversionRegistry.GetConversion<{x.FullName}>()",
                IsReadonly = true,
                IsStatic = true
            });

        var typeCasters = classInfo.TypeCasters
            .Select(x => new FieldWriter
            {
                Name = $"_{x.Name}",
                TypeName = x.FullName,
                Value = $"new()",
                IsReadonly = true,
                IsStatic = true
            });

        var collectionTypeCasters = classInfo.CollectionTypeCasters
            .Select(x => new FieldWriter
            {
                Name = $"_{x.Name}",
                TypeName = x.FullName,
                Value = $"new()",
                IsReadonly = true,
                IsStatic = true
            });

        var unitSystemStatusField = new FieldWriter
        {
            Name = "_UnitSystemStatus",
            TypeName = TypeNameConstants.UnitSystemStatus,
            Value = "UnitSystemStatus.Original"
        };
        var unitInfoFields = classInfo.Properties
            .Where(x => x.HasConverter)
            .Select(x => new FieldWriter
            {
                Comment = x.HasUnitSystemArgument.ToString(),
                Name = $"_{x.PropertyName}Units",
                TypeName = TypeNameConstants.UnitInfo,
                Value = $"(({TypeNameConstants.UnitSystem}){x.DefaultUnitSystem}).GetInfo(_{x.ConversionTypeName})"
            });

        return 
        [
            .. converterFields,
            .. typeCasters,
            .. collectionTypeCasters,
            unitSystemStatusField, 
            .. unitInfoFields
        ];
    }

    private static string GetFieldValueText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.IsRecord
            ? classInfo.GetRecordFieldValueText(methodName)
            : classInfo.GetClassFieldValueText(methodName);

    private static string GetClassFieldValueText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsValue || x.IsValueCollection)
            .Select(x => $"{x.PropertyName} = _{x.PropertyName}Units.UnitSystem.To{methodName ?? x.DefaultUnitSystemName}({x.PropertyName}, _{x.ConversionTypeName});")
            .Join("\n");

    private static string GetRecordFieldValueText(this ConvertibleClassInfo classInfo, string methodName = null) =>
    classInfo.Properties
        .Where(x => x.IsValue || x.IsValueCollection)
        .Select(x => $"{x.PropertyName} = _{x.PropertyName}Units.UnitSystem.To{methodName ?? x.DefaultUnitSystemName}({x.PropertyName}, _{x.ConversionTypeName}), // {x.HasUnitSystemArgument}")
        .Join("\n");

    private static string GetFieldUnitsText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.IsRecord ?
            classInfo.GetRecordFieldUnitsText(methodName) :
            classInfo.GetClassFieldUnitsText(methodName);

    private static string GetClassFieldUnitsText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsValue || x.IsValueCollection)
            .Select(x => $"_{x.PropertyName}Units = UnitSystem.{methodName ?? x.DefaultUnitSystemName}.GetInfo(_{x.ConversionTypeName});")
            .Join("\n");

    private static string GetRecordFieldUnitsText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsValue || x.IsValueCollection)
            .Select(x => $"_{x.PropertyName}Units = UnitSystem.{methodName ?? x.DefaultUnitSystemName}.GetInfo(_{x.ConversionTypeName}),")
            .Join("\n");

    private static string GetFieldCollectionText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.IsRecord ?
            classInfo.GetRecordFieldCollectionText(methodName) :
            classInfo.GetClassFieldCollectionText(methodName);

    private static string GetClassFieldCollectionText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsCollection)
            .Select(x => $"{x.GetPropertyNameWithCast()}.To{methodName ?? "Original"}();")
            .Join("\n");

    private static string GetRecordFieldCollectionText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsCollection)
            .Select(x => $"{x.PropertyName} = {x.GetPropertyNameWithCast()}.To{methodName ?? "Original"}(){x.GetCastBack()}{x.GetCollectionPropertyCaster()},")
            .Join("\n");

    private static string GetCollectionPropertyCaster(this PropertyInfo propertyInfo)
    {
        return propertyInfo.HasCollectionCaster
            ? $".CastCollection(_{propertyInfo.CollectionCasterName})"
            : "";
    }

    private static string GetFieldPropertyText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.IsRecord ?
            classInfo.GetRecordFieldPropertyText(methodName) :
            classInfo.GetClassFieldPropertyText(methodName);

    private static string GetClassFieldPropertyText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsProperty)
            .Select(x => $"{GetPropertyNameWithCaster(x)}.To{methodName ?? "Original"}();")
            .Join("\n");

    private static string GetRecordFieldPropertyText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsProperty)
            .Select(x => $"{x.PropertyName} = {GetPropertyNameWithCaster(x)}.To{methodName ?? "Original"}(),")
            .Join("\n");

    private static string GetPropertyNameWithCaster(this PropertyInfo propertyInfo) =>
        propertyInfo.HasTypeCaster
            ? $"_{propertyInfo.TypeCasterName}.Cast({propertyInfo.PropertyName})"
            : propertyInfo.PropertyName;

    private static string GetPropertyNameWithCast(this PropertyInfo propertyInfo) =>
    propertyInfo.HasTypeCaster
        ? $"{propertyInfo.PropertyName}.Cast(_{propertyInfo.TypeCasterName})"
        : propertyInfo.PropertyName;

    private static string GetCastBack(this PropertyInfo propertyInfo) =>
    propertyInfo.HasTypeCaster
        ? $".CastBack(_{propertyInfo.TypeCasterName})"
        : "";


    private static string GetBodyText(this ConvertibleClassInfo classInfo, 
        string fieldValueText,
        string fieldUnitsText,
        string fieldValueCollectionText,
        string fieldPropertyText,
        string UniSystem)
    {
        if (classInfo.IsRecord)
        {
            return $@"
return this with
{{
    {fieldValueText}
    {fieldUnitsText}
    {fieldValueCollectionText}
    {fieldPropertyText}
    _UnitSystemStatus = UnitSystemStatus.{UniSystem}
}};";
        }
        else
        {
            return $@"
{fieldValueText}
{fieldUnitsText}
{fieldValueCollectionText}
{fieldPropertyText}
_UnitSystemStatus = UnitSystemStatus.{UniSystem};
return this;";
        }
    }


    private static ClassMethodWriter CreateToMetricMethod(this ConvertibleClassInfo classInfo)
    {
        var fieldValueText = classInfo.GetFieldValueText("Metric");
        var fieldUnitsText = classInfo.GetFieldUnitsText("Metric");
        var fieldValueCollectionText = classInfo.GetFieldCollectionText("Metric");
        var fieldPropertyText = classInfo.GetFieldPropertyText("Metric");

        return new ClassMethodWriter
        {
            Name = "ToMetric",
            ReturnType = classInfo.FullName,
            Body = classInfo.GetBodyText(fieldValueText, fieldUnitsText, fieldValueCollectionText, fieldPropertyText, "Metric")
        };
    }

    private static ClassMethodWriter CreateToImperialMethod(this ConvertibleClassInfo classInfo)
    {
        var fieldValueText = classInfo.GetFieldValueText("Imperial");
        var fieldUnitsText = classInfo.GetFieldUnitsText("Imperial");
        var fieldValueCollectionText = classInfo.GetFieldCollectionText("Imperial");
        var fieldPropertyText = classInfo.GetFieldPropertyText("Imperial");

        return new ClassMethodWriter
        {
            Name = "ToImperial",
            ReturnType = classInfo.FullName,
            Body = classInfo.GetBodyText(fieldValueText, fieldUnitsText, fieldValueCollectionText, fieldPropertyText, "Imperial")
        };
    }

    private static ClassMethodWriter CreateToOriginalMethod(this ConvertibleClassInfo classInfo)
    {
        var fieldValueText = classInfo.GetFieldValueText();
        var fieldUnitsText = classInfo.GetFieldUnitsText();
        var fieldValueCollectionText = classInfo.GetFieldCollectionText();
        var fieldPropertyText = classInfo.GetFieldPropertyText();

        return new ClassMethodWriter
        {
            Name = "ToOriginal",
            ReturnType = classInfo.FullName,
            Body = classInfo.GetBodyText(fieldValueText, fieldUnitsText, fieldValueCollectionText, fieldPropertyText, "Original")
        };
    }


}

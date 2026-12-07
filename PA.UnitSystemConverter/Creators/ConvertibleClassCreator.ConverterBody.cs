using PA.UnitSystemConverter.Extensions;
using System.Linq;

namespace PA.UnitSystemConverter.Creators;

internal static partial class ConvertibleClassCreator
{
    private static string GetFieldValueText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.IsRecord
            ? classInfo.GetRecordFieldValueText(methodName)
            : classInfo.GetClassFieldValueText(methodName);

    private static string GetClassFieldValueText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsValue || x.IsValueCollection)
            .Select(x => $"{x.PropertyName} = _{x.PropertyName}Units.UnitSystem.To{methodName ?? x.DefaultUnitSystemName}({x.PropertyName}, {x.ConversionTypeInfo.FieldName}){x.GetCollectionPropertyCaster()};")
            .Join("\n");

    private static string GetRecordFieldValueText(this ConvertibleClassInfo classInfo, string methodName = null) =>
    classInfo.Properties
        .Where(x => x.IsValue || x.IsValueCollection)
        .Select(x => $"{x.PropertyName} = _{x.PropertyName}Units.UnitSystem.To{methodName ?? x.DefaultUnitSystemName}({x.PropertyName}, {x.ConversionTypeInfo.FieldName}){x.GetCollectionPropertyCaster()},")
        .Join("\n");

    private static string GetFieldUnitsText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.IsRecord ?
            classInfo.GetRecordFieldUnitsText(methodName) :
            classInfo.GetClassFieldUnitsText(methodName);

    private static string GetClassFieldUnitsText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsValue || x.IsValueCollection)
            .Select(x => $"_{x.PropertyName}Units = UnitSystem.{methodName ?? x.DefaultUnitSystemName}.GetInfo({x.ConversionTypeInfo.FieldName});")
            .Join("\n");

    private static string GetRecordFieldUnitsText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsValue || x.IsValueCollection)
            .Select(x => $"_{x.PropertyName}Units = UnitSystem.{methodName ?? x.DefaultUnitSystemName}.GetInfo({x.ConversionTypeInfo.FieldName}),")
            .Join("\n");

    private static string GetFieldCollectionText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.IsRecord ?
            classInfo.GetRecordFieldCollectionText(methodName) :
            classInfo.GetClassFieldCollectionText(methodName);

    private static string GetClassFieldCollectionText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsCollection)
            .Select(x => $"{x.PropertyName} = {x.GetPropertyNameWithCast()}.To{methodName ?? "Original"}(){x.GetCastBack()}{x.GetCollectionPropertyCaster()};")
            .Join("\n");

    private static string GetRecordFieldCollectionText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsCollection)
            .Select(x => $"{x.PropertyName} = {x.GetPropertyNameWithCast()}.To{methodName ?? "Original"}(){x.GetCastBack()}{x.GetCollectionPropertyCaster()},")
            .Join("\n");

    private static string GetCollectionPropertyCaster(this PropertyInfo propertyInfo)
    {
        return propertyInfo.HasCollectionCaster
            ? $".CastCollection({propertyInfo.CollectionCasterInfo.FieldName})"
            : "";
    }

    private static string GetFieldPropertyText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.IsRecord ?
            classInfo.GetRecordFieldPropertyText(methodName) :
            classInfo.GetClassFieldPropertyText(methodName);

    private static string GetClassFieldPropertyText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsProperty)
            .Select(x => $"{x.PropertyName} = {GetPropertyNameWithCaster(x)}?.To{methodName ?? "Original"}();")
            .Join("\n");

    private static string GetRecordFieldPropertyText(this ConvertibleClassInfo classInfo, string methodName = null) =>
        classInfo.Properties
            .Where(x => x.IsProperty)
            .Select(x => $"{x.PropertyName} = {GetPropertyNameWithCaster(x)}?.To{methodName ?? "Original"}(),")
            .Join("\n");

    private static string GetPropertyNameWithCaster(this PropertyInfo propertyInfo) =>
        propertyInfo.HasTypeCaster
            ? $"{propertyInfo.TypeCasterInfo.FieldName}.Cast({propertyInfo.PropertyName})"
            : propertyInfo.PropertyName;

    private static string GetPropertyNameWithCast(this PropertyInfo propertyInfo) =>
    propertyInfo.HasTypeCaster
        ? $"{propertyInfo.PropertyName}.Cast({propertyInfo.TypeCasterInfo.FieldName})"
        : propertyInfo.PropertyName;

    private static string GetCastBack(this PropertyInfo propertyInfo) =>
    propertyInfo.HasTypeCaster
        ? $".CastBack({propertyInfo.TypeCasterInfo.FieldName})"
        : "";


    private static string GenerateBodyText(this ConvertibleClassInfo classInfo,
        string fieldValueText,
        string fieldUnitsText,
        string fieldValueCollectionText,
        string fieldPropertyText,
        string UniSystem) =>
        classInfo.IsRecord
            ? classInfo.GenerateBodyTextForRecord(fieldValueText, fieldUnitsText, fieldValueCollectionText, fieldPropertyText, UniSystem)
            : classInfo.GenerateBodyTextForClass(fieldValueText, fieldUnitsText, fieldValueCollectionText, fieldPropertyText, UniSystem);

    private static string GenerateBodyTextForClass(this ConvertibleClassInfo classInfo,
        string fieldValueText,
        string fieldUnitsText,
        string fieldValueCollectionText,
        string fieldPropertyText,
        string UniSystem) =>
        $@"
        {fieldValueText}
        {fieldUnitsText}
        {fieldValueCollectionText}
        {fieldPropertyText}
        _UnitSystemStatus = UnitSystemStatus.{UniSystem};
        return this;";

    private static string GenerateBodyTextForRecord(this ConvertibleClassInfo classInfo,
        string fieldValueText,
        string fieldUnitsText,
        string fieldValueCollectionText,
        string fieldPropertyText,
        string UniSystem) =>
        $@"
return this with
{{
    {fieldValueText}
    {fieldUnitsText}
    {fieldValueCollectionText}
    {fieldPropertyText}
    _UnitSystemStatus = UnitSystemStatus.{UniSystem}
}};";
}

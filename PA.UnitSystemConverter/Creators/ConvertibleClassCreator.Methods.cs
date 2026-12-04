using PA.UnitSystemConverter.Writers;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Creators;

internal static partial class ConvertibleClassCreator
{
    private static IEnumerable<ClassMethodWriter> CreateMethodWriters(this ConvertibleClassInfo classInfo) =>
        [
            classInfo.CreateGetUnitSystemStatusMethod(),
            .. classInfo.CreateUnitInfoMethods(),
            classInfo.CreateToMetricMethod(),
            classInfo.CreateToImperialMethod(),
            classInfo.CreateToOriginalMethod()
        ];

    private static IEnumerable<ClassMethodWriter> CreateUnitInfoMethods(this ConvertibleClassInfo classInfo) =>
        classInfo.Properties
            .Where(x => x.HasConverter)
            .Select(x => new ClassMethodWriter
            {
                Name = $"Get{x.PropertyName}Units",
                ReturnType = TypeNameConstants.UnitInfo,
                Body = $"return _{x.PropertyName}Units;",
            });

    private static ClassMethodWriter CreateGetUnitSystemStatusMethod(this ConvertibleClassInfo classInfo) =>
        new ClassMethodWriter
        {
            Name = "GetUnitSystemStatus",
            ReturnType = TypeNameConstants.UnitSystemStatus,
            Body = "return _UnitSystemStatus;"
        };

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
            Body = classInfo.GenerateBodyText(fieldValueText, fieldUnitsText, fieldValueCollectionText, fieldPropertyText, "Metric")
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
            Body = classInfo.GenerateBodyText(fieldValueText, fieldUnitsText, fieldValueCollectionText, fieldPropertyText, "Imperial")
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
            Body = classInfo.GenerateBodyText(fieldValueText, fieldUnitsText, fieldValueCollectionText, fieldPropertyText, "Original")
        };
    }
}

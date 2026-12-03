using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Demo.Model;

[Convertible]
public partial record ModelCollectionRecord(
    [ConvertibleCollection] IEnumerable<ModelRecord> Tests,
    [ConvertibleProperty][TypeCaster<ModelRecordToIModelTypeCaster>] IModel MyModel, 
    string Type = "Record")
{
    private void Test()
    {
        var a = _ModelRecordToIModelTypeCaster.Cast(MyModel);
    }
}
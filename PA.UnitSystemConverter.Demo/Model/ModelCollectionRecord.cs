using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;
using PA.UnitSystemConverter.Test;
using System.Collections.Immutable;

namespace PA.UnitSystemConverter.Demo.Model;

[Convertible]
public partial record ModelCollectionRecord(
    [ConvertibleCollection<ImmutableListCaster<ModelRecord>>] ImmutableList<ModelRecord> Tests,
    [ConvertibleProperty<ModelRecordToIModelTypeCaster>] IModel MyModel, 
    string Type = "Record")
{
    private void Test()
    {
        var a = Tests.CastCollection(_ImmutableListCaster).ToMetric();
    }
}


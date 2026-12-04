using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;
using PA.UnitSystemConverter.Test;
using System.Collections.Immutable;

namespace PA.UnitSystemConverter.Demo.Model;

[Convertible]
public partial record ModelCollectionRecord(
    [ConvertibleCollection]
    [CollectionTypeCaster<ImmutableListCaster<IModel>>]
    [TypeCaster<ModelRecordToIModelTypeCaster>]
    ImmutableList<IModel> Tests,
    [ConvertibleProperty] 
    ModelRecord MyModel, 
    string Type = "Record")
{
    private void Test()
    {
        var a = Tests
            .Cast(_ModelRecordToIModelTypeCaster)
            .ToMetric()
            .CastBack(_ModelRecordToIModelTypeCaster)
            .CastCollection(_ImmutableListCaster);
    }
}


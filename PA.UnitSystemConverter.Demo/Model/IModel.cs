using PA.UnitSystemConverter.Core;
using System.Diagnostics.Contracts;

namespace PA.UnitSystemConverter.Demo.Model;

public interface IModel
{
    double Distance { get;  }
    float Temperature { get;  }
    IEnumerable<double?> Distances { get;  }
    
}


[Convertible]
public partial class ModelClass : IModel
{
    [ConvertibleValue<MeterToFeetConversion>]
    public double Distance { get; set; }
    [ConvertibleValue<CelsiusToFahrenheitConversion>]
    public float Temperature { get; set; }
    [ConvertibleValueCollection<MeterToFeetConversion>]
    public IEnumerable<double?> Distances { get; set; }
    
}

[Convertible]
public partial class ModelCollectionClass 
{
    [ConvertibleCollection]
    public IEnumerable<ModelClass> Tests { get; set; }

    [ConvertibleProperty]
    public ModelClass MyModel { get; set; }
    public string Type => "Class";
}

[Convertible]
public partial record ModelRecord(
    [ConvertibleValue<MeterToFeetConversion>] double Distance,
    [ConvertibleValue<CelsiusToFahrenheitConversion>] float Temperature,
    [ConvertibleValueCollection<MeterToFeetConversion>] IEnumerable<double?> Distances) : IModel;

[Convertible]
public partial record ModelCollectionRecord(
    [ConvertibleCollection] IEnumerable<ModelRecord> Tests,
    [ConvertibleProperty] ModelRecord MyModel, 
    string Type = "Record");
using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Demo.Model;

[Convertible]
public partial class ModelClass : IModel
{
    [ConvertibleValue<MeterToFeetConversion>]
    public double Distance { get; set; }
    [ConvertibleValue<CelsiusToFahrenheitConversion>]
    public float Temperature { get; set; }
    [ConvertibleValueCollection<MeterToFeetConversion>]
    public IEnumerable<double?> Distances { get; set; }
    [ConvertibleValue<DummyConversion>]
    public double DummyValue { get; set; }

}

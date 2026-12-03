using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Demo.Model;

[Convertible]
public partial record ModelRecord(
    [ConvertibleValue<MeterToFeetConversion>] double Distance,
    [ConvertibleValue<CelsiusToFahrenheitConversion>] float Temperature,
    [ConvertibleValueCollection<MeterToFeetConversion>] IEnumerable<double?> Distances) : IModel;

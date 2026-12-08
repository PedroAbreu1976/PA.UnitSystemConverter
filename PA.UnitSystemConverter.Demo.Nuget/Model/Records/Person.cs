using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Demo.Nuget.Model.Records;

[Convertible]
public partial record Person(
    [ConvertibleValue<MeterToFeetConversion>]
     double Height,
    [ConvertibleValue<KilogramToPoundConversion>]
     double Weight): IPerson;

using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Core.Tests.TestData.Records;

[Convertible]
public partial record Person(
    [ConvertibleValue<MeterToFeetConversion>]
     double Height,
    [ConvertibleValue<KilogramToPoundConversion>]
     double Weight): IPerson;

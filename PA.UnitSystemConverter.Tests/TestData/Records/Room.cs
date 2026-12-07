using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Core.Tests.TestData.Records;

[Convertible]
public partial record Room(

    [ConvertibleValue<SquareMeterToSquareFootConversion>]
     double Area,
    [ConvertibleValue<CelsiusToFahrenheitConversion>]
     float? Temperature,

    [ConvertibleValue<DummyConversion>]
     double DummyValue,

    [ConvertibleProperty]
    [TypeCaster<PersonCaster>]
     IPerson? Occupant) : IRoom;


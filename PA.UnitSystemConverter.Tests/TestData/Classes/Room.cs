using PA.UnitSystemConverter.Core;
namespace PA.UnitSystemConverter.Core.Tests.TestData.Classes;

[Convertible]
public partial class Room : IRoom
{
    [ConvertibleValue<SquareMeterToSquareFootConversion>]
    public double Area { get; set; }
    [ConvertibleValue<CelsiusToFahrenheitConversion>]
    public float? Temperature { get; set; }

    [ConvertibleValue<DummyConversion>]
    public double DummyValue { get; set; }

    [ConvertibleProperty]
    [TypeCaster<PersonCaster>]
    public IPerson? Occupant { get; set; }
}

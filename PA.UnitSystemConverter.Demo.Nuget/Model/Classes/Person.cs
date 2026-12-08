using PA.UnitSystemConverter.Core;
namespace PA.UnitSystemConverter.Demo.Nuget.Model.Classes;

[Convertible]
public partial class Person : IPerson
{
    [ConvertibleValue<MeterToFeetConversion>]
    public double Height { get; set; }
    [ConvertibleValue<KilogramToPoundConversion>]
    public double Weight { get; set; }
}

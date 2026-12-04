using PA.UnitSystemConverter.Core;
using System.Text.Json.Serialization;

namespace PA.UnitSystemConverter.Demo.Model.Classes;


public interface IRoom
{
    double Area { get; set; }
    float? Temperature { get; set; }
}

[Convertible]
public partial class Person
{
    [ConvertibleValue<MeterToFeetConversion>]
    public double Height { get; set; }
    [ConvertibleValue<KilogramToPoundConversion>]
    public double Weight { get; set; }
}

[Convertible]
public partial class Room : IRoom
{
    [ConvertibleValue<SquareMeterToSquareFootConversion>]
    public double Area { get; set; }
    [ConvertibleValue<CelsiusToFahrenheitConversion>]
    public float? Temperature { get; set; }

    [ConvertibleProperty]
    public Person? Occupant { get; set; }
}

[Convertible]
public partial class House
{
    [ConvertibleCollection]
    [CollectionTypeCaster<EnumerableCaster<IRoom>>]
    [TypeCaster<RoomCaster>]
    public IEnumerable<IRoom> Rooms { get; set; }

    [ConvertibleValueCollection<SquareMeterToSquareFootConversion>]
    public IEnumerable<double> Areas { get; private set; }

    public void LoadAreas()
    {
        Areas = Rooms.Select(x => x.Area);
    }
}

public class RoomCaster : ITypeCaster<IRoom?, Room?>
{
    public Room? Cast(IRoom? source) => source as Room;

    public IRoom? CastBack(Room? target) => target;

}

using PA.UnitSystemConverter.Core;
namespace PA.UnitSystemConverter.Demo.Nuget.Model.Classes;

[Convertible]
public partial class House
{
    [ConvertibleCollection]
    [CollectionTypeCaster<EnumerableCaster<IRoom>>]
    [TypeCaster<RoomCaster>]
    public IEnumerable<IRoom?>? Rooms { get; set; }

    [ConvertibleValueCollection<KilometerToMileConversion>]
    [CollectionTypeCaster<ArrayCaster<double?>>]
    public double?[]? DistanceToCoffeshops { get; set; }

    [ConvertibleProperty]
    public Person? Landlord { get; set; }
}

using PA.UnitSystemConverter.Core;
namespace PA.UnitSystemConverter.Core.Tests.TestData.Classes;

[Convertible]
public partial class House
{
    [ConvertibleCollection]
    [CollectionTypeCaster<EnumerableCaster<IRoom>>]
    [TypeCaster<RoomCaster>]
    public IEnumerable<IRoom?>? Rooms { get; set; }

    [ConvertibleValueCollection<KilometerToMileConversion>]
    public IEnumerable<double?>? DistanceToCoffeshops { get; set; }

    [ConvertibleProperty]
    public Person? Landlord { get; set; }
}

using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Tests.TestData;
using PA.UnitSystemConverter.Core.Tests.TestData.Classes;

namespace PA.UnitSystemConverter.Tests;

public class GeneratedClassTests
{
    static GeneratedClassTests()
    {
        TestConversionSetup.Initialize();
    }

    [Fact]
    public void Person_ConvertsValuesAndTracksUnitSystem()
    {
        var person = new Person { Height = 1.75, Weight = 70 };

        Assert.Equal(UnitSystemStatus.Original, person.GetUnitSystemStatus());
        Assert.Equal("Meter", person.GetHeightUnits().Name);
        Assert.Equal("m", person.GetHeightUnits().Symbol);
        Assert.Equal("Kilogram", person.GetWeightUnits().Name);
        Assert.Equal("kg", person.GetWeightUnits().Symbol);

        Assert.Same(person, person.ToImperial());

        Assert.Equal(1.75 * 3.280839895013123, person.Height, 10);
        Assert.Equal(70 / 0.45359237, person.Weight, 10);
        Assert.Equal(UnitSystemStatus.Imperial, person.GetUnitSystemStatus());
        Assert.Equal("Foot", person.GetHeightUnits().Name);
        Assert.Equal("ft", person.GetHeightUnits().Symbol);
        Assert.Equal("Pound", person.GetWeightUnits().Name);
        Assert.Equal("lb", person.GetWeightUnits().Symbol);

        person.ToImperial();
        Assert.Equal(1.75 * 3.280839895013123, person.Height, 10);
        Assert.Equal(70 / 0.45359237, person.Weight, 10);

        person.ToMetric();
        Assert.Equal(1.75, person.Height, 10);
        Assert.Equal(70, person.Weight, 10);
        Assert.Equal(UnitSystemStatus.Metric, person.GetUnitSystemStatus());
        Assert.Equal(UnitSystem.Metric, person.GetHeightUnits().UnitSystem);

        person.ToOriginal();
        Assert.Equal(1.75, person.Height, 10);
        Assert.Equal(70, person.Weight, 10);
        Assert.Equal(UnitSystemStatus.Original, person.GetUnitSystemStatus());
    }

    [Fact]
    public void Room_ConvertsValuesAndNestedOccupant()
    {
        var occupant = new Person { Height = 1.8, Weight = 80 };
        var room = new Room
        {
            Area = 12.5,
            Temperature = 20,
            DummyValue = 7,
            Occupant = occupant
        };

        Assert.Same(room, room.ToImperial());

        Assert.Equal(12.5 * 10.763910416709722, room.Area, 10);
        Assert.Equal(68, room.Temperature);
        Assert.Equal(7, room.DummyValue);
        Assert.Same(occupant, room.Occupant);
        Assert.Equal(1.8 * 3.280839895013123, occupant.Height, 10);
        Assert.Equal(80 / 0.45359237, occupant.Weight, 10);
        Assert.Equal("Square Foot", room.GetAreaUnits().Name);
        Assert.Equal("°F", room.GetTemperatureUnits().Symbol);
        Assert.Equal("Imperial Dummy", room.GetDummyValueUnits().Name);
        Assert.Equal(UnitSystemStatus.Imperial, room.GetUnitSystemStatus());
    }

    [Fact]
    public void Room_PreservesNullValuesAndNullOccupant()
    {
        var room = new Room { Area = 2, Temperature = null, DummyValue = 3, Occupant = null };

        room.ToImperial();

        Assert.Equal(2 * 10.763910416709722, room.Area, 10);
        Assert.Null(room.Temperature);
        Assert.Null(room.Occupant);
    }

    [Fact]
    public void House_ConvertsCollectionsAndNestedObjects()
    {
        var room = new Room
        {
            Area = 10,
            Temperature = 15,
            DummyValue = 1,
            Occupant = new Person { Height = 1.6, Weight = 60 }
        };
        var landlord = new Person { Height = 1.7, Weight = 65 };
        var house = new House
        {
            Rooms = new IRoom?[] { room, null },
            DistanceToCoffeshops = new double?[] { 1, null, 2.5 },
            Landlord = landlord
        };

        Assert.Same(house, house.ToImperial());

        var convertedRooms = Assert.IsAssignableFrom<IEnumerable<IRoom?>>(house.Rooms).ToArray();
        var convertedRoom = Assert.IsType<Room>(convertedRooms[0]);
        Assert.Null(convertedRooms[1]);
        Assert.Equal(10 * 10.763910416709722, convertedRoom.Area, 10);
        Assert.Equal(59, convertedRoom.Temperature);
        Assert.Equal(1.6 * 3.280839895013123, ((Person)convertedRoom.Occupant!).Height, 10);

        Assert.Equal(new double?[] { 1 / 1.609344, null, 2.5 / 1.609344 }, house.DistanceToCoffeshops);
        Assert.Equal(1.7 * 3.280839895013123, landlord.Height, 10);
        Assert.Equal(UnitSystemStatus.Imperial, house.GetUnitSystemStatus());
        Assert.Equal(UnitSystemStatus.Imperial, convertedRoom.GetUnitSystemStatus());

        house.ToOriginal();

        Assert.Equal(new double?[] { 1, null, 2.5 }, house.DistanceToCoffeshops);
        Assert.Equal(10, convertedRoom.Area, 10);
        Assert.Equal(15, convertedRoom.Temperature);
        Assert.Equal(1.6, ((Person)convertedRoom.Occupant!).Height, 10);
        Assert.Equal(1.7, landlord.Height, 10);
        Assert.Equal(UnitSystemStatus.Original, house.GetUnitSystemStatus());
    }

    [Fact]
    public void House_ConvertsNullCollectionsAndLandlordSafely()
    {
        var house = new House { Rooms = null, DistanceToCoffeshops = null, Landlord = null };

        house.ToImperial();

        Assert.Empty(house.Rooms!);
        Assert.Null(house.DistanceToCoffeshops);
        Assert.Null(house.Landlord);
        Assert.Equal(UnitSystemStatus.Imperial, house.GetUnitSystemStatus());
    }
}

using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Tests.TestData;
using RecordHouse = PA.UnitSystemConverter.Core.Tests.TestData.Records.House;
using RecordPerson = PA.UnitSystemConverter.Core.Tests.TestData.Records.Person;
using RecordRoom = PA.UnitSystemConverter.Core.Tests.TestData.Records.Room;

namespace PA.UnitSystemConverter.Tests;

public class GeneratedRecordTests
{
    static GeneratedRecordTests()
    {
        TestConversionSetup.Initialize();
    }

    [Fact]
    public void Person_ConversionsReturnUpdatedCopiesAndTrackUnitSystem()
    {
        var person = new RecordPerson(1.75, 70);

        Assert.Equal(UnitSystemStatus.Original, person.GetUnitSystemStatus());
        Assert.Equal("m", person.GetHeightUnits().Symbol);
        Assert.Equal("kg", person.GetWeightUnits().Symbol);

        var imperialPerson = person.ToImperial();

        Assert.NotSame(person, imperialPerson);
        Assert.Equal(1.75, person.Height);
        Assert.Equal(70, person.Weight);
        Assert.Equal(1.75 * 3.280839895013123, imperialPerson.Height, 10);
        Assert.Equal(70 / 0.45359237, imperialPerson.Weight, 10);
        Assert.Equal(UnitSystemStatus.Original, person.GetUnitSystemStatus());
        Assert.Equal(UnitSystemStatus.Imperial, imperialPerson.GetUnitSystemStatus());
        Assert.Equal("ft", imperialPerson.GetHeightUnits().Symbol);
        Assert.Equal("lb", imperialPerson.GetWeightUnits().Symbol);

        var metricPerson = imperialPerson.ToMetric();
        Assert.Equal(1.75, metricPerson.Height, 10);
        Assert.Equal(70, metricPerson.Weight, 10);
        Assert.Equal(UnitSystemStatus.Metric, metricPerson.GetUnitSystemStatus());

        var originalPerson = imperialPerson.ToOriginal();
        Assert.Equal(1.75, originalPerson.Height, 10);
        Assert.Equal(70, originalPerson.Weight, 10);
        Assert.Equal(UnitSystemStatus.Original, originalPerson.GetUnitSystemStatus());
    }

    [Fact]
    public void Room_ConvertsNullableValuesAndNestedRecordWithoutChangingSource()
    {
        var occupant = new RecordPerson(1.8, 80);
        var room = new RecordRoom(12.5, 20, 7, occupant);

        var imperialRoom = room.ToImperial();

        Assert.NotSame(room, imperialRoom);
        Assert.Equal(12.5, room.Area);
        Assert.Equal(20, room.Temperature);
        Assert.Same(occupant, room.Occupant);
        Assert.Equal(12.5 * 10.763910416709722, imperialRoom.Area, 10);
        Assert.Equal(68, imperialRoom.Temperature);
        Assert.Equal(7, imperialRoom.DummyValue);
        Assert.Equal("°F", imperialRoom.GetTemperatureUnits().Symbol);
        Assert.Equal(UnitSystemStatus.Imperial, imperialRoom.GetUnitSystemStatus());

        var imperialOccupant = Assert.IsType<RecordPerson>(imperialRoom.Occupant);
        Assert.NotSame(occupant, imperialOccupant);
        Assert.Equal(1.8, occupant.Height);
        Assert.Equal(1.8 * 3.280839895013123, imperialOccupant.Height, 10);
        Assert.Equal(UnitSystemStatus.Original, occupant.GetUnitSystemStatus());
        Assert.Equal(UnitSystemStatus.Imperial, imperialOccupant.GetUnitSystemStatus());

        var roomWithNullTemperature = new RecordRoom(2, null, 3, null).ToImperial();
        Assert.Null(roomWithNullTemperature.Temperature);
        Assert.Null(roomWithNullTemperature.Occupant);
    }

    [Fact]
    public void House_ConvertsCollectionsAndNestedRecords()
    {
        var room = new RecordRoom(10, 15, 1, new RecordPerson(1.6, 60));
        var landlord = new RecordPerson(1.7, 65);
        var house = new RecordHouse(
            new IRoom?[] { room, null },
            new double?[] { 1, null, 2.5 },
            landlord);

        var imperialHouse = house.ToImperial();

        Assert.NotSame(house, imperialHouse);
        Assert.Same(room, Assert.IsType<RecordRoom>(house.Rooms!.First()));
        Assert.Equal(new double?[] { 1, null, 2.5 }, house.DistanceToCoffeshops);
        Assert.Equal(new double?[] { 1 / 1.609344, null, 2.5 / 1.609344 }, imperialHouse.DistanceToCoffeshops);

        var convertedRooms = Assert.IsAssignableFrom<IEnumerable<IRoom?>>(imperialHouse.Rooms).ToArray();
        var convertedRoom = Assert.IsType<RecordRoom>(convertedRooms[0]);
        Assert.Null(convertedRooms[1]);
        Assert.Equal(10 * 10.763910416709722, convertedRoom.Area, 10);
        Assert.Equal(59, convertedRoom.Temperature);
        Assert.Equal(1.6 * 3.280839895013123, Assert.IsType<RecordPerson>(convertedRoom.Occupant).Height, 10);
        Assert.Equal(UnitSystemStatus.Imperial, convertedRoom.GetUnitSystemStatus());

        Assert.Equal(1.7, landlord.Height);
        Assert.Equal(1.7 * 3.280839895013123, imperialHouse.Landlord!.Height, 10);
        Assert.Equal(UnitSystemStatus.Imperial, imperialHouse.GetUnitSystemStatus());

        var originalHouse = imperialHouse.ToOriginal();
        Assert.Equal(new double?[] { 1, null, 2.5 }, originalHouse.DistanceToCoffeshops);
        Assert.Equal(10, Assert.IsType<RecordRoom>(originalHouse.Rooms!.First()).Area, 10);
        Assert.Equal(1.7, originalHouse.Landlord!.Height, 10);
        Assert.Equal(UnitSystemStatus.Original, originalHouse.GetUnitSystemStatus());
    }
}

internal static class TestConversionSetup
{
    static TestConversionSetup()
    {
        ConversionRegistry.RegisterConversion(new DummyConversion());
    }

    public static void Initialize()
    {
    }
}

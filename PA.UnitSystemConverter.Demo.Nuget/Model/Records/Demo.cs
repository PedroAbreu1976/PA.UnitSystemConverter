using System.Text;
using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Demo.Nuget.Model.Records;

internal static class Demo
{
    internal static string Run(int houseCount, ConversionOption conversionOption)
    {
        StringBuilder sb = new StringBuilder();
        var houses = CreateHouses(houseCount);

        foreach (var originalHouse in houses)
        {
            var house = originalHouse;
            sb.AppendLine(house.AsText());
            if (conversionOption == ConversionOption.ImperialToOriginal || conversionOption == ConversionOption.ImperialToMetric)
            {
                house = house.ToImperial();
            }
            else if (conversionOption == ConversionOption.MetricToOriginal || conversionOption == ConversionOption.MetricToImperial)
            {
                house = house.ToMetric();
            }
            sb.AppendLine(house.AsText());
            if (conversionOption == ConversionOption.ImperialToMetric)
            {
                house = house.ToMetric();
            }
            else if (conversionOption == ConversionOption.MetricToImperial)
            {
                house = house.ToImperial();
            }
            else if (conversionOption == ConversionOption.ImperialToOriginal || conversionOption == ConversionOption.MetricToOriginal)
            {
                house = house.ToOriginal();
            }
            sb.AppendLine(house.AsText());

        }

        return sb.ToString();
    }

    private static IEnumerable<House> CreateHouses(int houseCount) =>
        Enumerable.Range(0, houseCount)
            .Select(_ => CreateHouse());

    private static House CreateHouse()
    {
        var randomDistances = RandomNull()
            ? null
            : Enumerable.Range(0, 3)
                .Select(_ => new Random().NextDouble() * 10)
                .Select(x => RandomNull() ? new double?() : x)
                .ToList();

        var rooms = RandomNull()
            ? null
            : Enumerable.Range(0, 3)
                .Select(_ => CreateRoom())
                .ToList();

        return new House(
            DistanceToCoffeshops: randomDistances,
            Landlord: CreatePerson(),
            Rooms: rooms);
    }

    private static Room? CreateRoom() =>
        RandomNull() ? null : new Room(
            Area: 25,
            Temperature: RandomNull() ? new float?() : 18f,
            DummyValue: new Random().NextDouble() * 50,
            Occupant: CreatePerson());

    private static Person? CreatePerson() =>
        RandomNull() ? null : new Person(Height: 1.8, Weight: 75);


    private static bool RandomNull() =>
        new Random().Next(0, 2) == 0;

    private static string AsText(this IEnumerable<House> houses)
    {
        var sb = new StringBuilder();
        foreach (var house in houses)
        {
            sb.AppendLine(house.AsText());
        }
        return sb.ToString();
    }

    private static string AsText(this House house)
    {
        var distanceUnit = house.GetDistanceToCoffeshopsUnits().Symbol;

        var sb = new StringBuilder();
        sb.AppendLine("--------------------------------------");
        sb.AppendLine($"Units: {house.GetUnitSystemStatus()}");
        sb.AppendLine($"Landlord: {house.Landlord.AsText()}");
        sb.AppendLine($"Distance to Coffeeshops: {(house.DistanceToCoffeshops == null ? "None" : string.Join(", ", house.DistanceToCoffeshops))} {distanceUnit}");

        if (house.Rooms == null)
        {
            sb.AppendLine("\tRooms: None");
            return sb.ToString();
        }
        else
        {
            foreach (Room room in house.Rooms ?? [])
            {
                sb.AppendLine($"\tRoom: {room.AsText()}");
                if (room != null)
                {
                    sb.AppendLine($"\t\tOccupant: {room?.Occupant.AsText()}");
                }
            }
        }
        return sb.ToString();
    }

    private static string AsText(this IPerson? person)
    {
        if (person == null) return "None";
        var heightUnit = ((Person)person).GetHeightUnits().Symbol;
        var weightUnit = ((Person)person).GetWeightUnits().Symbol;
        return $"Height={person.Height.Round(2)} {heightUnit}, Weight={person.Weight.Round(2)} {weightUnit}";
    }

    private static string AsText(this Room? room)
    {
        if (room == null) return "None";
        var roomUnits = room.GetUnitSystemStatus();
        var areaUnit = room.GetAreaUnits().Symbol;
        var temperatureUnit = room.GetTemperatureUnits().Symbol;
        var dummyUnits = room.GetDummyValueUnits().Symbol;
        return $"Area={room.Area.Round(2)} {areaUnit}, Temperature={room.Temperature.Round(2)} {temperatureUnit}, DummyValue={room.DummyValue.Round(2)} {dummyUnits}";
    }
}

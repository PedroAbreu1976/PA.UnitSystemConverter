using PA.UnitSystemConverter.Core.Extensions;
using PA.UnitSystemConverter.Core.Tests.Model;

namespace PA.UnitSystemConverter.Core.Tests;

public class ConversionDirectionTests
{
    public static IEnumerable<object[]> KnownConversions =>
    [
        [new KilometerToMileConversion(), 1.609344, 1.0],
        [new MeterToFeetConversion(), 0.3048, 1.0],
        [new SquareMeterToSquareFootConversion(), 0.09290304, 1.0],
        [new KilogramToPoundConversion(), 0.45359237, 1.0],
        [new CelsiusToFahrenheitConversion(), 0.0, 32.0],
        [new CelsiusToFahrenheitConversion(), 100.0, 212.0]
    ];

    [Theory]
    [MemberData(nameof(KnownConversions))]
    public void BuiltInConversionsMatchKnownValues(IConversion conversion, double metric, double imperial)
    {
        Assert.Equal(imperial, metric.ToImperial(conversion), 9);
        Assert.Equal(metric, imperial.ToMetric(conversion), 9);
        Assert.Equal(metric, metric.ToImperial(conversion).ToMetric(conversion), 9);
    }

    [Fact]
    public void NullableFloatTemperatureConvertsInBothDirections()
    {
        var conversion = new CelsiusToFahrenheitConversion();
        float? metric = 18f;

        float? imperial = metric.ToImperial(conversion);

        Assert.Equal(64.4f, imperial!.Value, 4);
        Assert.Equal(18f, imperial.ToMetric(conversion)!.Value, 4);
        Assert.Null(((float?)null).ToImperial(conversion));
        Assert.Null(((float?)null).ToMetric(conversion));
    }

    [Fact]
    public void HouseDistancesPreserveValuesAndNullsAcrossRoundTrip()
    {
        var house = new House { DistanceToCoffeshops = new double?[] { null, 1.609344, 6.117635675337302 } };

        house.ToImperial();
        var imperial = house.DistanceToCoffeshops!.ToArray();

        Assert.Equal("mi", house.GetDistanceToCoffeshopsUnits().Symbol);
        Assert.Null(imperial[0]);
        Assert.Equal(1.0, imperial[1]!.Value, 9);
        Assert.Equal(6.117635675337302 / 1.609344, imperial[2]!.Value, 9);

        house.ToMetric();
        var metric = house.DistanceToCoffeshops!.ToArray();

        Assert.Equal("km", house.GetDistanceToCoffeshopsUnits().Symbol);
        Assert.Null(metric[0]);
        Assert.Equal(1.609344, metric[1]!.Value, 9);
        Assert.Equal(6.117635675337302, metric[2]!.Value, 9);
    }
}

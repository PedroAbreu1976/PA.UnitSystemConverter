using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests;

public class UnitSystemExtensionsTests
{
    private static readonly Conversion Conversion = new(0.5, -5.0, "meter", "foot", "m", "ft");

    [Fact]
    public void GetInfo_ReturnsUnitsForSelectedSystem()
    {
        UnitInfo metric = UnitSystem.Metric.GetInfo(Conversion);
        UnitInfo imperial = UnitSystem.Imperial.GetInfo(Conversion);

        Assert.Equal(UnitSystem.Metric, metric.UnitSystem);
        Assert.Equal("meter", metric.Name);
        Assert.Equal("m", metric.Symbol);
        Assert.Equal(UnitSystem.Imperial, imperial.UnitSystem);
        Assert.Equal("foot", imperial.Name);
        Assert.Equal("ft", imperial.Symbol);
    }

    [Fact]
    public void GetInfo_ThrowsForUnsupportedSystem()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((UnitSystem)99).GetInfo(Conversion));
    }

    [Fact]
    public void ToMetric_ScalarValuesConvertUnlessAlreadyMetric()
    {
        double? nullableDouble = 3.0;
        float? nullableFloat = 3.0f;
        double? nullDouble = null;
        float? nullFloat = null;

        Assert.Equal(16.0, UnitSystem.Imperial.ToMetric(3.0, Conversion));
        Assert.Equal(3.0, UnitSystem.Metric.ToMetric(3.0, Conversion));
        Assert.Equal(16.0f, UnitSystem.Imperial.ToMetric(3.0f, Conversion));
        Assert.Equal(3.0f, UnitSystem.Metric.ToMetric(3.0f, Conversion));
        Assert.Equal(16.0, UnitSystem.Imperial.ToMetric(nullableDouble, Conversion));
        Assert.Equal(3.0, UnitSystem.Metric.ToMetric(nullableDouble, Conversion));
        Assert.Null(UnitSystem.Imperial.ToMetric(nullDouble, Conversion));
        Assert.Null(UnitSystem.Metric.ToMetric(nullDouble, Conversion));
        Assert.Equal(16.0f, UnitSystem.Imperial.ToMetric(nullableFloat, Conversion));
        Assert.Equal(3.0f, UnitSystem.Metric.ToMetric(nullableFloat, Conversion));
        Assert.Null(UnitSystem.Imperial.ToMetric(nullFloat, Conversion));
        Assert.Null(UnitSystem.Metric.ToMetric(nullFloat, Conversion));
    }

    [Fact]
    public void ToImperial_ScalarValuesConvertUnlessAlreadyImperial()
    {
        double? nullableDouble = 16.0;
        float? nullableFloat = 16.0f;
        double? nullDouble = null;
        float? nullFloat = null;

        Assert.Equal(3.0, UnitSystem.Metric.ToImperial(16.0, Conversion));
        Assert.Equal(16.0, UnitSystem.Imperial.ToImperial(16.0, Conversion));
        Assert.Equal(3.0f, UnitSystem.Metric.ToImperial(16.0f, Conversion));
        Assert.Equal(16.0f, UnitSystem.Imperial.ToImperial(16.0f, Conversion));
        Assert.Equal(3.0, UnitSystem.Metric.ToImperial(nullableDouble, Conversion));
        Assert.Equal(16.0, UnitSystem.Imperial.ToImperial(nullableDouble, Conversion));
        Assert.Null(UnitSystem.Metric.ToImperial(nullDouble, Conversion));
        Assert.Null(UnitSystem.Imperial.ToImperial(nullDouble, Conversion));
        Assert.Equal(3.0f, UnitSystem.Metric.ToImperial(nullableFloat, Conversion));
        Assert.Equal(16.0f, UnitSystem.Imperial.ToImperial(nullableFloat, Conversion));
        Assert.Null(UnitSystem.Metric.ToImperial(nullFloat, Conversion));
        Assert.Null(UnitSystem.Imperial.ToImperial(nullFloat, Conversion));
    }

    [Fact]
    public void ToMetric_EnumerableValuesConvertAndPreserveNulls()
    {
        double?[] nullableDoubles = [3.0, null];
        float?[] nullableFloats = [3.0f, null];
        double[] doubles = [3.0, double.NaN];
        float[] floats = [3.0f, float.NaN];

        Assert.Equal(new double?[] { 16.0, null }, UnitSystem.Imperial.ToMetric(nullableDoubles, Conversion));
        Assert.Equal(new float?[] { 16.0f, null }, UnitSystem.Imperial.ToMetric(nullableFloats, Conversion));
        Assert.Equal(new double[] { 16.0, double.NaN }, UnitSystem.Imperial.ToMetric(doubles, Conversion));
        Assert.Equal(new float[] { 16.0f, float.NaN }, UnitSystem.Imperial.ToMetric(floats, Conversion));
        Assert.Same(nullableDoubles, UnitSystem.Metric.ToMetric(nullableDoubles, Conversion));
        Assert.Same(nullableFloats, UnitSystem.Metric.ToMetric(nullableFloats, Conversion));
        Assert.Same(doubles, UnitSystem.Metric.ToMetric(doubles, Conversion));
        Assert.Same(floats, UnitSystem.Metric.ToMetric(floats, Conversion));
        Assert.Null(UnitSystem.Imperial.ToMetric((IEnumerable<double?>?)null!, Conversion));
    }

    [Fact]
    public void ToImperial_EnumerableValuesConvertAndPreserveNulls()
    {
        double?[] nullableDoubles = [16.0, null];
        float?[] nullableFloats = [16.0f, null];
        double[] doubles = [16.0, double.NaN];
        float[] floats = [16.0f, float.NaN];

        Assert.Equal(new double?[] { 3.0, null }, UnitSystem.Metric.ToImperial(nullableDoubles, Conversion));
        Assert.Equal(new float?[] { 3.0f, null }, UnitSystem.Metric.ToImperial(nullableFloats, Conversion));
        Assert.Equal(new double[] { 3.0, double.NaN }, UnitSystem.Metric.ToImperial(doubles, Conversion));
        Assert.Equal(new float[] { 3.0f, float.NaN }, UnitSystem.Metric.ToImperial(floats, Conversion));
        Assert.Same(nullableDoubles, UnitSystem.Imperial.ToImperial(nullableDoubles, Conversion));
        Assert.Same(nullableFloats, UnitSystem.Imperial.ToImperial(nullableFloats, Conversion));
        Assert.Same(doubles, UnitSystem.Imperial.ToImperial(doubles, Conversion));
        Assert.Same(floats, UnitSystem.Imperial.ToImperial(floats, Conversion));
        Assert.Null(UnitSystem.Metric.ToImperial((IEnumerable<double?>?)null!, Conversion));
    }
}

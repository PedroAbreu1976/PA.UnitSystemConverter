using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests;

public class ConverterExtensionsTests
{
    private static readonly Conversion Conversion = new(0.5, -5.0, "metric", "imperial", "m", "i");

    [Fact]
    public void ScalarConversionsApplyFactorAndOffset()
    {
        Assert.Equal(16.0, 3.0.ToMetric(Conversion));
        Assert.Equal(3.0, 16.0.ToImperial(Conversion));
        Assert.Equal(16.0f, 3.0f.ToMetric(Conversion));
        Assert.Equal(3.0f, 16.0f.ToImperial(Conversion));
    }

    [Fact]
    public void NullableScalarConversionsConvertValuesAndPreserveNulls()
    {
        double? doubleValue = 3.0;
        float? floatValue = 3.0f;
        double? nullDouble = null;
        float? nullFloat = null;

        Assert.Equal(16.0, doubleValue.ToMetric(Conversion));
        Assert.Equal(3.0, ((double?)16.0).ToImperial(Conversion));
        Assert.Equal(16.0f, floatValue.ToMetric(Conversion));
        Assert.Equal(3.0f, ((float?)16.0f).ToImperial(Conversion));
        Assert.Null(nullDouble.ToMetric(Conversion));
        Assert.Null(nullDouble.ToImperial(Conversion));
        Assert.Null(nullFloat.ToMetric(Conversion));
        Assert.Null(nullFloat.ToImperial(Conversion));
    }

    [Fact]
    public void NullableEnumerableConversionsConvertValuesAndPreserveNulls()
    {
        float?[] floatValues = [3.0f, null];
        double?[] doubleValues = [3.0, null];

        Assert.Equal(new float?[] { 16.0f, null }, floatValues.ToMetric(Conversion));
        Assert.Equal(new float?[] { 3.0f, null }, new float?[] { 16.0f, null }.ToImperial(Conversion));
        Assert.Equal(new double?[] { 16.0, null }, doubleValues.ToMetric(Conversion));
        Assert.Equal(new double?[] { 3.0, null }, new double?[] { 16.0, null }.ToImperial(Conversion));
    }

    [Fact]
    public void EnumerableConversionsConvertValuesAndPreserveNaN()
    {
        float[] floatValues = [3.0f, float.NaN];
        double[] doubleValues = [3.0, double.NaN];

        Assert.Equal(new float[] { 16.0f, float.NaN }, floatValues.ToMetric(Conversion));
        Assert.Equal(new float[] { 3.0f, float.NaN }, new float[] { 16.0f, float.NaN }.ToImperial(Conversion));
        Assert.Equal(new double[] { 16.0, double.NaN }, doubleValues.ToMetric(Conversion));
        Assert.Equal(new double[] { 3.0, double.NaN }, new double[] { 16.0, double.NaN }.ToImperial(Conversion));
    }
}

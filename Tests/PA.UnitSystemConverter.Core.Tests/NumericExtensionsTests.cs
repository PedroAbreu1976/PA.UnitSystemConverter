using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests;

public class NumericExtensionsTests
{
    [Fact]
    public void Round_DoubleRoundsToRequestedDigitsAndUsesMidpointToEven()
    {
        Assert.Equal(12.35, 12.3456.Round(2));
        Assert.Equal(2.0, 2.5.Round(0));
    }

    [Fact]
    public void Round_NullableDoubleRoundsValueAndPreservesNull()
    {
        double? value = 12.3456;
        double? nullValue = null;

        Assert.Equal(12.35, value.Round(2));
        Assert.Null(nullValue.Round(2));
    }

    [Fact]
    public void Round_FloatRoundsToRequestedDigitsAndUsesMidpointToEven()
    {
        Assert.Equal(12.35f, 12.3456f.Round(2));
        Assert.Equal(2.0f, 2.5f.Round(0));
    }

    [Fact]
    public void Round_NullableFloatRoundsValueAndPreservesNull()
    {
        float? value = 12.3456f;
        float? nullValue = null;

        Assert.Equal(12.35f, value.Round(2));
        Assert.Null(nullValue.Round(2));
    }
}

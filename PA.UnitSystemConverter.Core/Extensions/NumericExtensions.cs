using System;

namespace PA.UnitSystemConverter.Core.Extensions;

public static class NumericExtensions
{
    public static double? Round(this double? value, int digits) 
        => value.HasValue ? Math.Round(value.Value, digits) : null;

    public static double Round(this double value, int digits)
        => Math.Round(value, digits);

    public static float? Round(this float? value, int digits)
        => value.HasValue ? (float?)Math.Round(value.Value, digits) : null;

    public static float Round(this float value, int digits)
        => (float)Math.Round(value, digits);
}

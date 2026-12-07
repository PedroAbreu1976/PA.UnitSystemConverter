using System;

namespace PA.UnitSystemConverter.Core.Extensions;

/// <summary>Provides rounding helpers for floating-point values.</summary>
public static class NumericExtensions
{
    /// <summary>Rounds a nullable double to the specified number of digits.</summary>
    /// <param name="value">The value to round, or null.</param>
    /// <param name="digits">The number of fractional digits to retain.</param>
    /// <returns>The rounded value, or null when <paramref name="value"/> is null.</returns>
    public static double? Round(this double? value, int digits)
        => value.HasValue ? Math.Round(value.Value, digits) : null;

    /// <summary>Rounds a double to the specified number of digits.</summary>
    /// <param name="value">The value to round.</param>
    /// <param name="digits">The number of fractional digits to retain.</param>
    /// <returns>The rounded value.</returns>
    public static double Round(this double value, int digits)
        => Math.Round(value, digits);

    /// <summary>Rounds a nullable float to the specified number of digits.</summary>
    /// <param name="value">The value to round, or null.</param>
    /// <param name="digits">The number of fractional digits to retain.</param>
    /// <returns>The rounded value, or null when <paramref name="value"/> is null.</returns>
    public static float? Round(this float? value, int digits)
        => value.HasValue ? (float?)Math.Round(value.Value, digits) : null;

    /// <summary>Rounds a float to the specified number of digits.</summary>
    /// <param name="value">The value to round.</param>
    /// <param name="digits">The number of fractional digits to retain.</param>
    /// <returns>The rounded value.</returns>
    public static float Round(this float value, int digits)
        => (float)Math.Round(value, digits);
}

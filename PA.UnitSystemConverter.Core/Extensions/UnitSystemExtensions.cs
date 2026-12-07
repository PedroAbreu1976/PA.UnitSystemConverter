using PA.UnitSystemConverter.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Core.Extensions;

/// <summary>Provides conversions that account for a value's current unit system.</summary>
public static class UnitSystemExtensions
{
    /// <summary>Gets the display name and symbol for a conversion in the specified unit system.</summary>
    /// <param name="unitSystem">The unit system whose unit information is requested.</param>
    /// <param name="conversion">The conversion metadata to query.</param>
    /// <returns>The name and symbol for the selected unit.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="unitSystem"/> is not supported.</exception>
    public static UnitInfo GetInfo(this UnitSystem unitSystem, IConversion conversion)
    {
        return unitSystem switch
        {
            UnitSystem.Metric => new UnitInfo(unitSystem, conversion.MetricUnit, conversion.MetricUnitSymbol),
            UnitSystem.Imperial => new UnitInfo(unitSystem, conversion.ImperialUnit, conversion.ImperialUnitSymbol),
            _ => throw new ArgumentOutOfRangeException(nameof(unitSystem), unitSystem, null)
        };
    }

    /// <summary>Converts a nullable double to metric units unless already metric.</summary>
    /// <param name="unitSystem">The value's current unit system.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The value in metric units.</returns>
    public static double? ToMetric(this UnitSystem unitSystem, double? value, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? value.ToMetric(conversion) : value;

    /// <summary>Converts a double to metric units unless already metric.</summary>
    /// <param name="unitSystem">The value's current unit system.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The value in metric units.</returns>
    public static double ToMetric(this UnitSystem unitSystem, double value, IConversion conversion)=>
        unitSystem != UnitSystem.Metric ? value.ToMetric(conversion) : value;

    /// <summary>Converts a nullable float to metric units unless already metric.</summary>
    /// <param name="unitSystem">The value's current unit system.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The value in metric units.</returns>
    public static float? ToMetric(this UnitSystem unitSystem, float? value, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? value.ToMetric(conversion) : value;

    /// <summary>Converts a float to metric units unless already metric.</summary>
    /// <param name="unitSystem">The value's current unit system.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The value in metric units.</returns>
    public static float ToMetric(this UnitSystem unitSystem, float value, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? value.ToMetric(conversion) : value;

    /// <summary>Converts a nullable double to imperial units unless already imperial.</summary>
    /// <param name="unitSystem">The value's current unit system.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The value in imperial units.</returns>
    public static double? ToImperial(this UnitSystem unitSystem, double? value, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? value.ToImperial(conversion) : value;

    /// <summary>Converts a double to imperial units unless already imperial.</summary>
    /// <param name="unitSystem">The value's current unit system.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The value in imperial units.</returns>
    public static double ToImperial(this UnitSystem unitSystem, double value, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? value.ToImperial(conversion) : value;

    /// <summary>Converts a nullable float to imperial units unless already imperial.</summary>
    /// <param name="unitSystem">The value's current unit system.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The value in imperial units.</returns>
    public static float? ToImperial(this UnitSystem unitSystem, float? value, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? value.ToImperial(conversion) : value;

    /// <summary>Converts a float to imperial units unless already imperial.</summary>
    /// <param name="unitSystem">The value's current unit system.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The value in imperial units.</returns>
    public static float ToImperial(this UnitSystem unitSystem, float value, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? value.ToImperial(conversion) : value;






    /// <summary>Converts a sequence of nullable doubles to metric units unless already metric.</summary>
    /// <param name="unitSystem">The sequence's current unit system.</param>
    /// <param name="values">The values to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in metric units, or null if <paramref name="values"/> is null.</returns>
    public static IEnumerable<double?> ToMetric(this UnitSystem unitSystem, IEnumerable<double?> values, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? values?.Select(v => v.ToMetric(conversion)) : values;

    /// <summary>Converts a sequence of doubles to metric units unless already metric.</summary>
    /// <param name="unitSystem">The sequence's current unit system.</param>
    /// <param name="values">The values to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in metric units, or null if <paramref name="values"/> is null.</returns>
    public static IEnumerable<double> ToMetric(this UnitSystem unitSystem, IEnumerable<double> values, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? values?.Select(v => v.ToMetric(conversion)) : values;

    /// <summary>Converts a sequence of nullable floats to metric units unless already metric.</summary>
    /// <param name="unitSystem">The sequence's current unit system.</param>
    /// <param name="values">The values to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in metric units, or null if <paramref name="values"/> is null.</returns>
    public static IEnumerable<float?> ToMetric(this UnitSystem unitSystem, IEnumerable<float?> values, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? values?.Select(v => v.ToMetric(conversion)) : values;

    /// <summary>Converts a sequence of floats to metric units unless already metric.</summary>
    /// <param name="unitSystem">The sequence's current unit system.</param>
    /// <param name="values">The values to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in metric units, or null if <paramref name="values"/> is null.</returns>
    public static IEnumerable<float> ToMetric(this UnitSystem unitSystem, IEnumerable<float> values, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? values?.Select(v => v.ToMetric(conversion)) : values;

    /// <summary>Converts a sequence of nullable doubles to imperial units unless already imperial.</summary>
    /// <param name="unitSystem">The sequence's current unit system.</param>
    /// <param name="values">The values to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in imperial units, or null if <paramref name="values"/> is null.</returns>
    public static IEnumerable<double?> ToImperial(this UnitSystem unitSystem, IEnumerable<double?> values, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? values?.Select(v => v.ToImperial(conversion)) : values;

    /// <summary>Converts a sequence of doubles to imperial units unless already imperial.</summary>
    /// <param name="unitSystem">The sequence's current unit system.</param>
    /// <param name="values">The values to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in imperial units, or null if <paramref name="values"/> is null.</returns>
    public static IEnumerable<double> ToImperial(this UnitSystem unitSystem, IEnumerable<double> values, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? values?.Select(v => v.ToImperial(conversion)) : values;

    /// <summary>Converts a sequence of nullable floats to imperial units unless already imperial.</summary>
    /// <param name="unitSystem">The sequence's current unit system.</param>
    /// <param name="values">The values to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in imperial units, or null if <paramref name="values"/> is null.</returns>
    public static IEnumerable<float?> ToImperial(this UnitSystem unitSystem, IEnumerable<float?> values, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? values?.Select(v => v.ToImperial(conversion)) : values;

    /// <summary>Converts a sequence of floats to imperial units unless already imperial.</summary>
    /// <param name="unitSystem">The sequence's current unit system.</param>
    /// <param name="values">The values to convert.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in imperial units, or null if <paramref name="values"/> is null.</returns>
    public static IEnumerable<float> ToImperial(this UnitSystem unitSystem, IEnumerable<float> values, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? values?.Select(v => v.ToImperial(conversion)) : values;
}

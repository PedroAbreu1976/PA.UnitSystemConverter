using PA.UnitSystemConverter.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Core.Extensions;

public static class UnitSystemExtensions
{
    public static UnitInfo GetInfo(this UnitSystem unitSystem, IConversion conversion)
    {
        return unitSystem switch
        {
            UnitSystem.Metric => new UnitInfo(unitSystem, conversion.MetricUnit, conversion.MetricUnitSymbol),
            UnitSystem.Imperial => new UnitInfo(unitSystem, conversion.ImperialUnit, conversion.ImperialUnitSymbol),
            _ => throw new ArgumentOutOfRangeException(nameof(unitSystem), unitSystem, null)
        };
    }

    public static double? ToMetric(this UnitSystem unitSystem, double? value, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? value.ToMetric(conversion) : value;

    public static double ToMetric(this UnitSystem unitSystem, double value, IConversion conversion)=>
        unitSystem != UnitSystem.Metric ? value.ToMetric(conversion) : value;

    public static float? ToMetric(this UnitSystem unitSystem, float? value, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? value.ToMetric(conversion) : value;

    public static float ToMetric(this UnitSystem unitSystem, float value, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? value.ToMetric(conversion) : value;

    public static double? ToImperial(this UnitSystem unitSystem, double? value, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? value.ToImperial(conversion) : value;

    public static double ToImperial(this UnitSystem unitSystem, double value, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? value.ToImperial(conversion) : value;

    public static float? ToImperial(this UnitSystem unitSystem, float? value, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? value.ToImperial(conversion) : value;

    public static float ToImperial(this UnitSystem unitSystem, float value, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? value.ToImperial(conversion) : value;






    public static IEnumerable<double?> ToMetric(this UnitSystem unitSystem, IEnumerable<double?> values, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? values?.Select(v => v.ToMetric(conversion)) : values;

    public static IEnumerable<double> ToMetric(this UnitSystem unitSystem, IEnumerable<double> values, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? values?.Select(v => v.ToMetric(conversion)) : values;

    public static IEnumerable<float?> ToMetric(this UnitSystem unitSystem, IEnumerable<float?> values, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? values?.Select(v => v.ToMetric(conversion)) : values;

    public static IEnumerable<float> ToMetric(this UnitSystem unitSystem, IEnumerable<float> values, IConversion conversion) =>
        unitSystem != UnitSystem.Metric ? values?.Select(v => v.ToMetric(conversion)) : values;

    public static IEnumerable<double?> ToImperial(this UnitSystem unitSystem, IEnumerable<double?> values, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? values?.Select(v => v.ToImperial(conversion)) : values;

    public static IEnumerable<double> ToImperial(this UnitSystem unitSystem, IEnumerable<double> values, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? values?.Select(v => v.ToImperial(conversion)) : values;

    public static IEnumerable<float?> ToImperial(this UnitSystem unitSystem, IEnumerable<float?> values, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? values?.Select(v => v.ToImperial(conversion)) : values;

    public static IEnumerable<float> ToImperial(this UnitSystem unitSystem, IEnumerable<float> values, IConversion conversion) =>
        unitSystem != UnitSystem.Imperial ? values?.Select(v => v.ToImperial(conversion)) : values;
}

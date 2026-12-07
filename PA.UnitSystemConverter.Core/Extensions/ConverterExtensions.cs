using PA.UnitSystemConverter.Core;
using System;
using System.Collections.Generic;
using System.Linq;
//using System.Numerics.Tensors;

namespace PA.UnitSystemConverter.Core.Extensions;

/// <summary>Provides numeric conversions between metric and imperial units.</summary>
public static class ConverterExtensions
{
    /// <summary>Converts a nullable double from imperial units to metric units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="value">The imperial value, or null.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The metric value, or null when <paramref name="value"/> is null.</returns>
    public static double? ToMetric<T>(this double? value, T conversion)
        where T : IConversion
    {
        return (value - conversion.Offset) / conversion.Factor;
    }

    /// <summary>Converts a nullable float from imperial units to metric units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="value">The imperial value, or null.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The metric value, or null when <paramref name="value"/> is null.</returns>
    public static float? ToMetric<T>(this float? value, T conversion)
        where T : IConversion
    {
        return (value - (float)conversion.Offset) / (float)conversion.Factor;
    }

    /// <summary>Converts a nullable double from metric units to imperial units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="value">The metric value, or null.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The imperial value, or null when <paramref name="value"/> is null.</returns>
    public static double? ToImperial<T>(this double? value, T conversion)
        where T : IConversion
    {
        return value * conversion.Factor + conversion.Offset;
    }

    /// <summary>Converts a nullable float from metric units to imperial units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="value">The metric value, or null.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The imperial value, or null when <paramref name="value"/> is null.</returns>
    public static float? ToImperial<T>(this float? value, T conversion)
        where T : IConversion
    {
        return value * (float)conversion.Factor + (float)conversion.Offset;
    }

    /// <summary>Converts a double from imperial units to metric units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="value">The imperial value.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The metric value.</returns>
    public static double ToMetric<T>(this double value, T conversion)
        where T : IConversion
    {
        return (value - conversion.Offset) / conversion.Factor;
    }

    /// <summary>Converts a float from imperial units to metric units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="value">The imperial value.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The metric value.</returns>
    public static float ToMetric<T>(this float value, T conversion)
        where T : IConversion
    {
        return (value - (float)conversion.Offset) / (float)conversion.Factor;
    }

    /// <summary>Converts a double from metric units to imperial units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="value">The metric value.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The imperial value.</returns>
    public static double ToImperial<T>(this double value, T conversion)
        where T : IConversion
    {
        return value * conversion.Factor + conversion.Offset;
    }

    /// <summary>Converts a float from metric units to imperial units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="value">The metric value.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The imperial value.</returns>
    public static float ToImperial<T>(this float value, T conversion)
        where T : IConversion
    {
        return value * (float)conversion.Factor + (float)conversion.Offset;
    }

    //public static Span<float> ToImperial<T>(this Span<float> values, T conversion)
    //    where T : IConversion
    //{
    //    TensorPrimitives.Multiply(values, (float)conversion.Factor, values);
    //    if (conversion.Offset != 0.0)
    //    {
    //        TensorPrimitives.Add(values, (float)conversion.Offset, values);
    //    }
    //    return values;
    //}

    //public static Span<double> ToImperial<T>(this Span<double> values, T conversion)
    //    where T : IConversion
    //{
    //    TensorPrimitives.Multiply(values, conversion.Factor, values);
    //    if (conversion.Offset != 0.0)
    //    {
    //        TensorPrimitives.Add(values, conversion.Offset, values);
    //    }
    //    return values;
    //}

    //public static Span<float> ToMetric<T>(this Span<float> values, T conversion)
    //    where T : IConversion
    //{
    //    if (conversion.Offset != 0.0)
    //    {
    //        TensorPrimitives.Add(values, -(float)conversion.Offset, values);
    //    }
    //    TensorPrimitives.Multiply(values, 1.0f / (float)conversion.Factor, values);

    //    return values;
    //}

    //public static Span<double> ToMetric<T>(this Span<double> values, T conversion)
    //    where T : IConversion
    //{
    //    if (conversion.Offset != 0.0)
    //    {
    //        TensorPrimitives.Add(values, -conversion.Offset, values);
    //    }
    //    TensorPrimitives.Multiply(values, 1.0 / conversion.Factor, values);

    //    return values;
    //}

    /// <summary>Converts a sequence of nullable floats from imperial units to metric units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="values">The imperial values.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in metric units.</returns>
    public static IEnumerable<float?> ToMetric<T>(this IEnumerable<float?> values, T conversion) where T : IConversion =>
        values.Select(x => x.ToMetric(conversion));

    /// <summary>Converts a sequence of nullable floats from metric units to imperial units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="values">The metric values.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in imperial units.</returns>
    public static IEnumerable<float?> ToImperial<T>(this IEnumerable<float?> values, T conversion) where T : IConversion =>
        values.Select(x => x.HasValue ? x.Value.ToImperial(conversion) : (float?)null);

    /// <summary>Converts a sequence of floats from imperial units to metric units, preserving NaN values.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="values">The imperial values.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in metric units.</returns>
    public static IEnumerable<float> ToMetric<T>(this IEnumerable<float> values, T conversion) where T : IConversion =>
        values.Select(x => !float.IsNaN(x) ? x.ToMetric(conversion) : x);

    /// <summary>Converts a sequence of floats from metric units to imperial units, preserving NaN values.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="values">The metric values.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in imperial units.</returns>
    public static IEnumerable<float> ToImperial<T>(this IEnumerable<float> values, T conversion) where T : IConversion =>
        values.Select(x => !float.IsNaN(x) ? x.ToImperial(conversion) : x);

    /// <summary>Converts a sequence of nullable doubles from imperial units to metric units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="values">The imperial values.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in metric units.</returns>
    public static IEnumerable<double?> ToMetric<T>(this IEnumerable<double?> values, T conversion) where T : IConversion =>
        values.Select(x => x.HasValue ? x.Value.ToMetric(conversion) : (double?)null);

    /// <summary>Converts a sequence of nullable doubles from metric units to imperial units.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="values">The metric values.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in imperial units.</returns>
    public static IEnumerable<double?> ToImperial<T>(this IEnumerable<double?> values, T conversion) where T : IConversion =>
        values.Select(x => x.HasValue ? x.Value.ToImperial(conversion) : (double?)null);

    /// <summary>Converts a sequence of doubles from imperial units to metric units, preserving NaN values.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="values">The imperial values.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in metric units.</returns>
    public static IEnumerable<double> ToMetric<T>(this IEnumerable<double> values, T conversion) where T : IConversion =>
        values.Select(x => !double.IsNaN(x) ? x.ToMetric(conversion) : x);

    /// <summary>Converts a sequence of doubles from metric units to imperial units, preserving NaN values.</summary>
    /// <typeparam name="T">The conversion metadata type.</typeparam>
    /// <param name="values">The metric values.</param>
    /// <param name="conversion">The conversion to apply.</param>
    /// <returns>The values in imperial units.</returns>
    public static IEnumerable<double> ToImperial<T>(this IEnumerable<double> values, T conversion) where T : IConversion =>
        values.Select(x => !double.IsNaN(x) ? x.ToImperial(conversion) : x);
}

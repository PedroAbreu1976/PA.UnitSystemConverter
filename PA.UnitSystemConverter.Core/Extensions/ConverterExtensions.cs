using PA.UnitSystemConverter.Core;
using System;
using System.Collections.Generic;
using System.Linq;
//using System.Numerics.Tensors;

namespace PA.UnitSystemConverter.Core.Extensions;

public static class ConverterExtensions
{
    public static double? ToMetric<T>(this double? value, T conversion)
        where T : IConversion
    {
        return value * conversion.Factor + conversion.Offset;
    }

    public static float? ToMetric<T>(this float? value, T conversion)
        where T : IConversion
    {
        return value * (float)conversion.Factor + (float)conversion.Offset;
    }

    public static double? ToImperial<T>(this double? value, T conversion)
        where T : IConversion
    {
        return (value - conversion.Offset) / conversion.Factor;
    }

    public static float? ToImperial<T>(this float? value, T conversion)
        where T : IConversion
    {
        return (value - (float)conversion.Offset) / (float)conversion.Factor;
    }

    public static double ToMetric<T>(this double value, T conversion)
        where T : IConversion
    {
        return value * conversion.Factor + conversion.Offset;
    }

    public static float ToMetric<T>(this float value, T conversion)
        where T : IConversion
    {
        return value * (float)conversion.Factor + (float)conversion.Offset;
    }

    public static double ToImperial<T>(this double value, T conversion)
        where T : IConversion
    {
        return (value - conversion.Offset) / conversion.Factor;
    }

    public static float ToImperial<T>(this float value, T conversion)
        where T : IConversion
    {
        return (value - (float)conversion.Offset) / (float)conversion.Factor;
    }

    //public static Span<float> ToMetric<T>(this Span<float> values, T conversion)
    //    where T : IConversion
    //{
    //    TensorPrimitives.Multiply(values, (float)conversion.Factor, values);
    //    if (conversion.Offset != 0.0)
    //    {
    //        TensorPrimitives.Add(values, (float)conversion.Offset, values);
    //    }
    //    return values;
    //}

    //public static Span<double> ToMetric<T>(this Span<double> values, T conversion)
    //    where T : IConversion
    //{
    //    TensorPrimitives.Multiply(values, conversion.Factor, values);
    //    if (conversion.Offset != 0.0)
    //    {
    //        TensorPrimitives.Add(values, conversion.Offset, values);
    //    }
    //    return values;
    //}

    //public static Span<float> ToImperial<T>(this Span<float> values, T conversion)
    //    where T : IConversion
    //{
    //    if (conversion.Offset != 0.0)
    //    {
    //        TensorPrimitives.Add(values, -(float)conversion.Offset, values);
    //    }
    //    TensorPrimitives.Multiply(values, 1.0f / (float)conversion.Factor, values);

    //    return values;
    //}

    //public static Span<double> ToImperial<T>(this Span<double> values, T conversion)
    //    where T : IConversion
    //{
    //    if (conversion.Offset != 0.0)
    //    {
    //        TensorPrimitives.Add(values, -conversion.Offset, values);
    //    }
    //    TensorPrimitives.Multiply(values, 1.0 / conversion.Factor, values);

    //    return values;
    //}

    public static IEnumerable<float?> ToMetric<T>(this IEnumerable<float?> values, T conversion) where T : IConversion =>
        values.Select(x => x.ToMetric(conversion));

    public static IEnumerable<float?> ToImperial<T>(this IEnumerable<float?> values, T conversion) where T : IConversion =>
        values.Select(x => x.HasValue ? x.Value.ToImperial(conversion) : (float?)null);

    public static IEnumerable<float> ToMetric<T>(this IEnumerable<float> values, T conversion) where T : IConversion =>
        values.Select(x => !float.IsNaN(x) ? x.ToMetric(conversion) : x);

    public static IEnumerable<float> ToImperial<T>(this IEnumerable<float> values, T conversion) where T : IConversion =>
        values.Select(x => !float.IsNaN(x) ? x.ToImperial(conversion) : x);

    public static IEnumerable<double?> ToMetric<T>(this IEnumerable<double?> values, T conversion) where T : IConversion =>
        values.Select(x => x.HasValue ? x.Value.ToMetric(conversion) : (double?)null);

    public static IEnumerable<double?> ToImperial<T>(this IEnumerable<double?> values, T conversion) where T : IConversion =>
        values.Select(x => x.HasValue ? x.Value.ToImperial(conversion) : (double?)null);

    public static IEnumerable<double> ToMetric<T>(this IEnumerable<double> values, T conversion) where T : IConversion =>
        values.Select(x => !double.IsNaN(x) ? x.ToMetric(conversion) : x);

    public static IEnumerable<double> ToImperial<T>(this IEnumerable<double> values, T conversion) where T : IConversion =>
        values.Select(x => !double.IsNaN(x) ? x.ToImperial(conversion) : x);
}

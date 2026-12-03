using PA.UnitSystemConverter.Core;
using System.Collections.Generic;
//using System.Collections.Immutable;
using System.Linq;

namespace PA.UnitSystemConverter.Core.Extensions;

public static class ConverterRecordExtensions
{
    public static IEnumerable<T> ToOriginal<T>(this IEnumerable<T> items) where T : class, IConvertibleRecord<T>
    {
        return items?.Select(item => item?.ToOriginal()) ?? [];
    }

    public static IEnumerable<T> ToMetric<T>(this IEnumerable<T> items) where T : class, IConvertibleRecord<T>
    {
        return items?.Select(item => item?.ToMetric()) ?? [];
    }

    public static IEnumerable<T> ToImperial<T>(this IEnumerable<T> items) where T : class, IConvertibleRecord<T>
    {
        return items?.Select(item => item?.ToImperial()) ?? [];
    }

    public static T[]? ToMetric<T>(this T[]? items) where T : IConvertibleRecord<T>
    {
        return items?.Select(item => item.ToMetric()).ToArray();
    }

    public static T[]? ToImperial<T>(this T[]? items) where T : IConvertibleRecord<T>
    {
        return items?.Select(item => item.ToImperial()).ToArray();
    }

    public static IList<T>? ToMetric<T>(this IList<T> items) where T : IConvertibleRecord<T>
    {
        return items?.Select(item => item.ToMetric()).ToList();
    }

    public static IList<T>? ToImperial<T>(this IList<T> items) where T : IConvertibleRecord<T>
    {
        return items?.Select(item => item.ToImperial()).ToList();
    }

    //public static ImmutableArray<T>? ToMetric<T>(this ImmutableArray<T>? items) where T : IConvertibleRecord<T>
    //{
    //    return items?.Select(item => item.ToMetric()).ToImmutableArray();
    //}

    //public static ImmutableArray<T>? ToImperial<T>(this ImmutableArray<T>? items) where T : IConvertibleRecord<T>
    //{
    //    return items?.Select(item => item.ToImperial()).ToImmutableArray();
    //}

    //public static ImmutableArray<T> ToMetric<T>(this ImmutableArray<T> items) where T : IConvertibleRecord<T>
    //{
    //    return items.Select(item => item.ToMetric()).ToImmutableArray();
    //}

    //public static ImmutableArray<T> ToImperial<T>(this ImmutableArray<T> items) where T : IConvertibleRecord<T>
    //{
    //    return items.Select(item => item.ToImperial()).ToImmutableArray();
    //}

    //public static ImmutableList<T>? ToMetric<T>(this ImmutableList<T>? items) where T : IConvertibleRecord<T>
    //{
    //    return items?.Select(item => item.ToMetric()).ToImmutableList();
    //}

    //public static ImmutableList<T>? ToImperial<T>(this ImmutableList<T>? items) where T : IConvertibleRecord<T>
    //{
    //    return items?.Select(item => item.ToImperial()).ToImmutableList();
    //}
}

using PA.UnitSystemConverter.Core;
using System.Collections.Generic;
//using System.Collections.Immutable;
using System.Linq;

namespace PA.UnitSystemConverter.Core.Extensions;

/// <summary>Provides unit-system conversion helpers for record sequences and collections.</summary>
public static class ConverterRecordExtensions
{
    /// <summary>Creates a sequence of records restored to their original unit system.</summary>
    /// <typeparam name="T">The self-converting record type.</typeparam>
    /// <param name="items">The records to convert.</param>
    /// <returns>A sequence containing the converted records, or an empty sequence if <paramref name="items"/> is null.</returns>
    public static IEnumerable<T> ToOriginal<T>(this IEnumerable<T> items) where T : class, IConvertibleRecord<T>
    {
        return items?.Select(item => item?.ToOriginal()) ?? [];
    }

    /// <summary>Creates a sequence of records converted to metric units.</summary>
    /// <typeparam name="T">The self-converting record type.</typeparam>
    /// <param name="items">The records to convert.</param>
    /// <returns>A sequence containing the converted records, or an empty sequence if <paramref name="items"/> is null.</returns>
    public static IEnumerable<T> ToMetric<T>(this IEnumerable<T> items) where T : class, IConvertibleRecord<T>
    {
        return items?.Select(item => item?.ToMetric()) ?? [];
    }

    /// <summary>Creates a sequence of records converted to imperial units.</summary>
    /// <typeparam name="T">The self-converting record type.</typeparam>
    /// <param name="items">The records to convert.</param>
    /// <returns>A sequence containing the converted records, or an empty sequence if <paramref name="items"/> is null.</returns>
    public static IEnumerable<T> ToImperial<T>(this IEnumerable<T> items) where T : class, IConvertibleRecord<T>
    {
        return items?.Select(item => item?.ToImperial()) ?? [];
    }

    /// <summary>Creates an array of records converted to metric units.</summary>
    /// <typeparam name="T">The self-converting record type.</typeparam>
    /// <param name="items">The records to convert, or null.</param>
    /// <returns>The converted array, or null when <paramref name="items"/> is null.</returns>
    public static T[]? ToMetric<T>(this T[]? items) where T : IConvertibleRecord<T>
    {
        return items?.Select(item => item.ToMetric()).ToArray();
    }

    /// <summary>Creates an array of records converted to imperial units.</summary>
    /// <typeparam name="T">The self-converting record type.</typeparam>
    /// <param name="items">The records to convert, or null.</param>
    /// <returns>The converted array, or null when <paramref name="items"/> is null.</returns>
    public static T[]? ToImperial<T>(this T[]? items) where T : IConvertibleRecord<T>
    {
        return items?.Select(item => item.ToImperial()).ToArray();
    }

    /// <summary>Creates a list of records converted to metric units.</summary>
    /// <typeparam name="T">The self-converting record type.</typeparam>
    /// <param name="items">The records to convert, or null.</param>
    /// <returns>The converted list, or null when <paramref name="items"/> is null.</returns>
    public static IList<T>? ToMetric<T>(this IList<T> items) where T : IConvertibleRecord<T>
    {
        return items?.Select(item => item.ToMetric()).ToList();
    }

    /// <summary>Creates a list of records converted to imperial units.</summary>
    /// <typeparam name="T">The self-converting record type.</typeparam>
    /// <param name="items">The records to convert, or null.</param>
    /// <returns>The converted list, or null when <paramref name="items"/> is null.</returns>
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

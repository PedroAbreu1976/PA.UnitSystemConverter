using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PA.UnitSystemConverter.Core.Extensions;

/// <summary>Provides in-place unit-system conversion helpers for class sequences.</summary>
public static class ConverterClassExtensions
{
    private const int ParallelThreshold = 100;

    /// <summary>Restores each class in the sequence to its original unit system.</summary>
    /// <typeparam name="T">The self-converting class type.</typeparam>
    /// <param name="items">The classes to convert.</param>
    /// <returns>The original sequence after its elements have been converted.</returns>
    public static IEnumerable<T> ToOriginal<T>(this IEnumerable<T> items) where T : IConvertibleClass<T>
    {
        items?.ForEachParallel(item => item?.ToOriginal());
        return items;
    }

    /// <summary>Converts each class in the sequence to the metric unit system.</summary>
    /// <typeparam name="T">The self-converting class type.</typeparam>
    /// <param name="items">The classes to convert.</param>
    /// <returns>The original sequence after its elements have been converted.</returns>
    public static IEnumerable<T> ToMetric<T>(this IEnumerable<T> items) where T : IConvertibleClass<T>
    {
        items?.ForEachParallel(item => item?.ToMetric());
        return items;
    }

    /// <summary>Converts each class in the sequence to the imperial unit system.</summary>
    /// <typeparam name="T">The self-converting class type.</typeparam>
    /// <param name="items">The classes to convert.</param>
    /// <returns>The original sequence after its elements have been converted.</returns>
    public static IEnumerable<T> ToImperial<T>(this IEnumerable<T> items) where T : IConvertibleClass<T>
    {
        items?.ForEachParallel(item => item?.ToImperial());
        return items;
    }

    private static void ForEachParallel<T>(this IEnumerable<T> items, Action<T> action)
    {
        var count = items.Count();

        if (count < ParallelThreshold)
        {
            foreach (var item in items)
            {
                action(item);
            }
            return;
        }
        Parallel.ForEach(items, action);
    }
}

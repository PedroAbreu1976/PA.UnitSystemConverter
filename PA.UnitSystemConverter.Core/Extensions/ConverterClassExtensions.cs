using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PA.UnitSystemConverter.Core.Extensions;

public static class ConverterClassExtensions
{
    private const int ParallelThreshold = 100;

    public static IEnumerable<T> ToOriginal<T>(this IEnumerable<T> items) where T : IConvertibleClass<T>
    {
        items?.ForEachParallel(item => item?.ToOriginal());
        return items;
    }

    public static IEnumerable<T> ToMetric<T>(this IEnumerable<T> items) where T : IConvertibleClass<T>
    {
        items?.ForEachParallel(item => item?.ToMetric());
        return items;
    }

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

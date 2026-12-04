using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Core;

public interface ICollectionCaster
{
    Type EnumerableType { get; }

    IEnumerable Cast(IEnumerable items);
}

public interface ICollectionCaster<TCollection, TItem> : ICollectionCaster
    where TCollection : IEnumerable<TItem?>
    where TItem : class
{
    TCollection Cast(IEnumerable<TItem?> items);

    IEnumerable ICollectionCaster.Cast(IEnumerable items) =>
        Cast(items?.Cast<TItem?>() ?? []);

}

public class EnumerableCaster<TItem> : ICollectionCaster<IEnumerable<TItem?>, TItem>
    where TItem : class
{
    public Type EnumerableType { get; } = typeof(IEnumerable<>);

    public IEnumerable<TItem?> Cast(IEnumerable<TItem?> items)
     => items ?? [];
}

public class ListCaster<TItem> : ICollectionCaster<List<TItem?>, TItem>
    where TItem : class
{
    public Type EnumerableType { get; } = typeof(List<>);

    public List<TItem?> Cast(IEnumerable<TItem?> items)
        => items as List<TItem?> ?? items?.ToList() ?? [];
}

public class ArrayCaster<TItem> : ICollectionCaster<TItem?[], TItem>
    where TItem : class
{
    public Type EnumerableType { get; } = typeof(System.Array);

    public TItem?[] Cast(IEnumerable<TItem?> items)
        => items as TItem?[] ?? items?.ToArray() ?? [];
}

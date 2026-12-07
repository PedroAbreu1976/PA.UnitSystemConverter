using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Core;

/// <summary>Provides collection casting through a non-generic interface.</summary>
public interface ICollectionCaster
{
    /// <summary>Gets the collection type produced by this caster.</summary>
    Type EnumerableType { get; }

    /// <summary>Casts an untyped sequence to the configured collection type.</summary>
    /// <param name="items">The items to cast.</param>
    /// <returns>The cast collection as a non-generic sequence.</returns>
    IEnumerable Cast(IEnumerable items);
}

/// <summary>Provides strongly typed casting to a collection of reference-type items.</summary>
/// <typeparam name="TCollection">The collection type produced by the caster.</typeparam>
/// <typeparam name="TItem">The item type in the collection.</typeparam>
public interface ICollectionCaster<TCollection, TItem> : ICollectionCaster
    where TCollection : IEnumerable<TItem?>
    //where TItem : class
{
    /// <summary>Casts the supplied items to the configured collection type.</summary>
    /// <param name="items">The items to cast.</param>
    /// <returns>The items in the configured collection type.</returns>
    TCollection Cast(IEnumerable<TItem?> items);

    IEnumerable ICollectionCaster.Cast(IEnumerable items) =>
        Cast(items?.Cast<TItem?>() ?? []);

}

/// <summary>Casts items to an enumerable collection.</summary>
/// <typeparam name="TItem">The item type in the collection.</typeparam>
public class EnumerableCaster<TItem> : ICollectionCaster<IEnumerable<TItem?>, TItem>
    //where TItem : class
{
    /// <summary>Gets the generic enumerable type represented by this caster.</summary>
    public Type EnumerableType { get; } = typeof(IEnumerable<>);

    /// <summary>Returns the items as an enumerable sequence.</summary>
    /// <param name="items">The items to cast.</param>
    /// <returns>The input sequence, or an empty sequence if it is null.</returns>
    public IEnumerable<TItem?> Cast(IEnumerable<TItem?> items)
     => items ?? [];
}

/// <summary>Casts items to a list.</summary>
/// <typeparam name="TItem">The item type in the list.</typeparam>
public class ListCaster<TItem> : ICollectionCaster<List<TItem?>, TItem>
    //where TItem : class
{
    /// <summary>Gets the generic list type represented by this caster.</summary>
    public Type EnumerableType { get; } = typeof(List<>);

    /// <summary>Returns the items as a list.</summary>
    /// <param name="items">The items to cast.</param>
    /// <returns>The input list or a list containing the input items.</returns>
    public List<TItem?> Cast(IEnumerable<TItem?> items)
        => items as List<TItem?> ?? items?.ToList() ?? [];
}

/// <summary>Casts items to an array.</summary>
/// <typeparam name="TItem">The item type in the array.</typeparam>
public class ArrayCaster<TItem> : ICollectionCaster<TItem?[], TItem>
    //where TItem : class
{
    /// <summary>Gets the array type represented by this caster.</summary>
    public Type EnumerableType { get; } = typeof(System.Array);

    /// <summary>Returns the items as an array.</summary>
    /// <param name="items">The items to cast.</param>
    /// <returns>The input array or an array containing the input items.</returns>
    public TItem?[] Cast(IEnumerable<TItem?> items)
        => items as TItem?[] ?? items?.ToArray() ?? [];
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Core.Extensions;

/// <summary>Provides extension methods for converting values and sequences with type casters.</summary>
public static class CasterExtensions
{
    /// <summary>Casts each non-null item in a sequence to the target type.</summary>
    /// <typeparam name="TSource">The input item type.</typeparam>
    /// <typeparam name="TTarget">The output item type.</typeparam>
    /// <param name="items">The items to cast.</param>
    /// <param name="caster">The caster used for each item.</param>
    /// <returns>The converted sequence, preserving null items; an empty sequence if <paramref name="items"/> is null.</returns>
    public static IEnumerable<TTarget?> Cast<TSource, TTarget>(
        this IEnumerable<TSource?> items,
        ITypeCaster<TSource?, TTarget?> caster)
        where TTarget : IConvertible<TTarget>
    {
        if(caster is null)
        {
            throw new ArgumentNullException(nameof(caster));
        }
        return items?.Select(item => item is null ? default : caster.Cast(item)) ?? [];
    }

    /// <summary>Casts each non-null item in a sequence back to the source type.</summary>
    /// <typeparam name="TSource">The restored item type.</typeparam>
    /// <typeparam name="TTarget">The input item type.</typeparam>
    /// <param name="items">The items to cast back.</param>
    /// <param name="caster">The caster used for each item.</param>
    /// <returns>The restored sequence, preserving null items; an empty sequence if <paramref name="items"/> is null.</returns>
    public static IEnumerable<TSource?> CastBack<TSource, TTarget>(
        this IEnumerable<TTarget?> items,
        ITypeCaster<TSource?, TTarget?> caster)
        where TTarget : IConvertible<TTarget>
    {
        if(caster is null)
        {
            throw new ArgumentNullException(nameof(caster));
        }
        return items?.Select(item => item is null ? default : caster.CastBack(item)) ?? [];
    }

    /// <summary>Casts a nullable value to the target type.</summary>
    /// <typeparam name="TSource">The input value type.</typeparam>
    /// <typeparam name="TTarget">The output value type.</typeparam>
    /// <param name="item">The value to cast.</param>
    /// <param name="caster">The caster to use.</param>
    /// <returns>The cast value, or null when <paramref name="item"/> is null.</returns>
    public static TTarget? Cast<TSource, TTarget>(
        this TSource? item,
        ITypeCaster<TSource, TTarget?> caster)
        where TTarget : IConvertible<TTarget>
    {
        if(caster is null)
        {
            throw new ArgumentNullException(nameof(caster));
        }
        return item is null ? default : caster.Cast(item);
    }

    /// <summary>Casts a nullable value back to the source type.</summary>
    /// <typeparam name="TSource">The restored value type.</typeparam>
    /// <typeparam name="TTarget">The input value type.</typeparam>
    /// <param name="item">The value to cast back.</param>
    /// <param name="caster">The caster to use.</param>
    /// <returns>The restored value, or null when <paramref name="item"/> is null.</returns>
    public static TSource? CastBack<TSource, TTarget>(
       this TTarget? item,
       ITypeCaster<TSource, TTarget> caster)
       where TTarget : IConvertible<TTarget>
    {
        if(caster is null)
        {
            throw new ArgumentNullException(nameof(caster));
        }
        return item is null ? default : caster.CastBack(item);
    }

    /// <summary>Casts a sequence to the configured collection type.</summary>
    /// <typeparam name="TCollection">The output collection type.</typeparam>
    /// <typeparam name="TItem">The collection item type.</typeparam>
    /// <param name="items">The items to put in the collection.</param>
    /// <param name="caster">The collection caster to use.</param>
    /// <returns>The converted collection.</returns>
    public static TCollection CastCollection<TCollection, TItem>(
        this IEnumerable<TItem?> items,
        ICollectionCaster<TCollection, TItem> caster)
        where TCollection : IEnumerable<TItem?>
        //where TItem : class
    {
        if (caster is null)
        {
            throw new ArgumentNullException(nameof(caster));
        }
        return caster.Cast(items);
    }
}

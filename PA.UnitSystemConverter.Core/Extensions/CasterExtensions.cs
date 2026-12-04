using System;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Core.Extensions;

public static class CasterExtensions
{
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
}

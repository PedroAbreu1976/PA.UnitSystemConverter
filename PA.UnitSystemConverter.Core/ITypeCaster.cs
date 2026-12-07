using System;

namespace PA.UnitSystemConverter.Core;

/// <summary>Provides untyped forward and reverse casting operations.</summary>
public interface ITypeCaster
{
    /// <summary>Casts a source object to its target representation.</summary>
    /// <param name="source">The value to cast.</param>
    /// <returns>The cast value.</returns>
    object Cast(object source);
    /// <summary>Casts a target object back to its source representation.</summary>
    /// <param name="target">The value to cast back.</param>
    /// <returns>The restored value.</returns>
    object CastBack(object target);
}

/// <summary>Provides strongly typed forward and reverse casting operations.</summary>
/// <typeparam name="TSource">The input type for forward casting.</typeparam>
/// <typeparam name="TTarget">The output type for forward casting.</typeparam>
public interface ITypeCaster<TSource, TTarget> : ITypeCaster
    where TTarget : IConvertible<TTarget>
{
    /// <summary>Casts a source value to the target type.</summary>
    /// <param name="source">The value to cast.</param>
    /// <returns>The cast value.</returns>
    TTarget Cast(TSource source);
    /// <summary>Casts a target value back to the source type.</summary>
    /// <param name="target">The value to cast back.</param>
    /// <returns>The restored value.</returns>
    TSource CastBack(TTarget target);

    object ITypeCaster.Cast(object source)
    {
        if (source is TSource typedSource)
        {
            return Cast(typedSource);
        }
        throw new InvalidOperationException($"Invalid source type. Expected {typeof(TSource).Name}, but got {source?.GetType().Name ?? "null"}");
    }

    object ITypeCaster.CastBack(object target)
    {
        if (target is TTarget typedTarget)
        {
            return CastBack(typedTarget);
        }
        throw new InvalidOperationException($"Invalid target type. Expected {typeof(TTarget).Name}, but got {target?.GetType().Name ?? "null"}");
    }
}

/// <summary>Base class for strongly typed value casters.</summary>
/// <typeparam name="TSource">The input type for forward casting.</typeparam>
/// <typeparam name="TTarget">The output type for forward casting.</typeparam>
public abstract class TypeCaster<TSource, TTarget> : ITypeCaster<TSource, TTarget>
    where TTarget : IConvertible<TTarget>
{
    /// <inheritdoc />
    public abstract TTarget Cast(TSource source);
    /// <inheritdoc />
    public abstract TSource CastBack(TTarget target);
}

/// <summary>A caster that returns values unchanged in both directions.</summary>
/// <typeparam name="T">The type of value being cast.</typeparam>
public class GenericTypeCaster<T> : TypeCaster<T, T>
    where T : IConvertible<T>
{
    /// <inheritdoc />
    public override T Cast(T source)
    {
        return source;
    }
    /// <inheritdoc />
    public override T CastBack(T target)
    {
        return target;
    }
}

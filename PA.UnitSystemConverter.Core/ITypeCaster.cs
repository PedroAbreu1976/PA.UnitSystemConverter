using System;

namespace PA.UnitSystemConverter.Core;

public interface ITypeCaster
{
    object Cast(object source);
    object CastBack(object target);
}

public interface ITypeCaster<TSource, TTarget> : ITypeCaster
    where TTarget : IConvertible<TTarget>
{
    TTarget Cast(TSource source);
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

public abstract class TypeCaster<TSource, TTarget> : ITypeCaster<TSource, TTarget>
    where TTarget : IConvertible<TTarget>
{

    public abstract TTarget Cast(TSource source);
    public abstract TSource CastBack(TTarget target);
}

public class GenericTypeCaster<T> : TypeCaster<T, T>
    where T : IConvertible<T>
{
    public override T Cast(T source)
    {
        return source;
    }
    public override T CastBack(T target)
    {
        return target;
    }
}

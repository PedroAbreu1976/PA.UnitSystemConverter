using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Demo.Model;

namespace PA.UnitSystemConverter.Demo;

public static class TypeCasterRegistry
{
    private static readonly Dictionary<(Type SourceType, Type TargetType), object> _casters = new();
    public static void RegisterCaster<TSource, TTarget>(ITypeCaster<TSource, TTarget> caster)
        where TTarget : IConvertible<TTarget>
    {
        var key = (typeof(TSource), typeof(TTarget));
        _casters[key] = caster;
    }
    public static ITypeCaster<TSource, TTarget> GetCaster<TSource, TTarget>()
        where TTarget : IConvertible<TTarget>
    {
        var key = (typeof(TSource), typeof(TTarget));
        if (!_casters.TryGetValue(key, out var caster))
        {
            if(typeof(TSource) == typeof(TTarget))
            {
                var genericCaster = new GenericTypeCaster<TTarget>();
                RegisterCaster(genericCaster);
                return (ITypeCaster<TSource, TTarget>)genericCaster;
            }
            throw new InvalidOperationException($"No {typeof(ITypeCaster<,>).Name} registered for {typeof(TSource)} to {typeof(TTarget)}");
            
        }
        return (ITypeCaster<TSource, TTarget>)caster;
    }
}

public interface ITypeCaster<TSource, TTarget>
    where TTarget : IConvertible<TTarget>
{
    TTarget? Cast(TSource source);
    TSource? CastBack(TTarget? target);
}

public abstract class TypeCaster<TSource, TTarget> : ITypeCaster<TSource, TTarget>
    where TTarget : IConvertible<TTarget>
{

    public abstract TTarget? Cast(TSource? source);
    public abstract TSource? CastBack(TTarget? target);
}

public class GenericTypeCaster<T> : TypeCaster<T, T>
    where T : IConvertible<T>
{
    public override T? Cast(T? source)
    {
        return source;
    }
    public override T? CastBack(T? target)
    {
        return target;
    }
}

public class ModelClassTypeCaster : TypeCaster<IModel, ModelClass>
{
    public override ModelClass? Cast(IModel? source)
    {
        return source as ModelClass;
    }
    public override IModel? CastBack(ModelClass? target)
    {
        return target;
    }
}

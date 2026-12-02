using PA.UnitSystemConverter.Demo.Model;
using System.Collections.Immutable;

namespace PA.UnitSystemConverter.Core;

public interface ITypeConverter<TSource, TTarget>
    where TTarget : IConvertible<TTarget>
{
    TTarget? Convert(TSource? source);
    TSource? ConvertBack(TTarget? target);
}

public abstract class TypeConverter<TSource, TTarget> : ITypeConverter<TSource, TTarget>
    where TTarget : IConvertible<TTarget>
{

    public abstract TTarget? Convert(TSource? source);
    public abstract TSource? ConvertBack(TTarget? target);
}

public class GenericTypeConverter<T>: TypeConverter<T, T>
    where T : IConvertible<T>
{
    public override T? Convert(T? source)
    {
        return source;
    }
    public override T? ConvertBack(T? target)
    {
        return target;
    }
}

public class ModelClassTypeConverter : TypeConverter<IModel, ModelClass>
{
    public override ModelClass? Convert(IModel?  source)
    {
        return source as ModelClass;
    }
    public override IModel? ConvertBack(ModelClass? target)
    {
        return target;
    }
}

public interface IEnumerableConverter<TCollection, TItem>
    where TItem : IConvertible<TItem>
    where TCollection : IEnumerable<TItem?>
{
        Type EnumerableType { get; }
        TCollection ToOriginal(IEnumerable<TItem?> items);
}

public abstract class EnumerableConverter<TCollection, TItem> : IEnumerableConverter<TCollection, TItem>
    where TItem : IConvertible<TItem>
    where TCollection : IEnumerable<TItem?>
{
    public Type EnumerableType => typeof(TCollection).GetGenericTypeDefinition();

    public abstract TCollection ToOriginal(IEnumerable<TItem?> items);
}

public class EnumerableConverter<TItem> : EnumerableConverter<IEnumerable<TItem>, TItem>
    where TItem : IConvertible<TItem>
{
    public override IEnumerable<TItem> ToOriginal(IEnumerable<TItem?> items)
    {
        return items;
    }
}

public class ListConverter<TItem> : EnumerableConverter<List<TItem?>, TItem>
    where TItem : IConvertible<TItem>
{
    public override List<TItem?> ToOriginal(IEnumerable<TItem?> items)
    {
        return items as List<TItem?> ?? items?.ToList() ?? new List<TItem?>();

    }
}

public class ArrayConverter<TItem> : IEnumerableConverter<TItem?[], TItem>
    where TItem : class,IConvertible<TItem>
{
    public Type EnumerableType => typeof(IConvertible[]);

    public TItem?[] ToOriginal(IEnumerable<TItem?> items)
    {
        return items as TItem?[] ?? items?.ToArray() ?? Array.Empty<TItem?>();
    }
}

public class ImmutableArrayConverter<TItem> : EnumerableConverter<ImmutableArray<TItem?>, TItem>
    where TItem : IConvertible<TItem>
{
    public override ImmutableArray<TItem?> ToOriginal(IEnumerable<TItem?> items)
    {
        return items?.ToImmutableArray() ?? ImmutableArray<TItem?>.Empty;
    }
}

public class ImmutableListConverter<TItem> : EnumerableConverter<ImmutableList<TItem?>, TItem>
    where TItem : IConvertible<TItem>
{
    public override ImmutableList<TItem?> ToOriginal(IEnumerable<TItem?> items)
    {
        return items?.ToImmutableList() ?? ImmutableList<TItem?>.Empty;
    }
}

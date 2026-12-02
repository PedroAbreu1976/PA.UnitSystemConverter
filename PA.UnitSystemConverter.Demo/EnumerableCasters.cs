using PA.UnitSystemConverter.Core;
using System.Collections;
using System.Collections.Immutable;
using System.Text;

namespace PA.UnitSystemConverter.Test;

public static class EnumerableCasterRegistry
{
    private static readonly Dictionary<Type, ICollectionCaster> _casters = new()
    {
        [typeof(List<>)] = new ListCaster(),
        [typeof(System.Array)] = new ArrayCaster(),
        [typeof(IEnumerable<>)] = new EnumerableConverter()

    };

    public static void Register(ICollectionCaster caster)
    {
        _casters[caster.EnumerableType] = caster;
    }

    public static ICollectionCaster? GetCaster<T>()
        where T : IEnumerable
    {
        return GetCaster(GetType<T>());
    }

    public static ICollectionCaster? GetCaster(Type enumerableType)
    {
        if (_casters.TryGetValue(enumerableType, out var caster))
        {
            return caster;
        }
        throw new InvalidOperationException($"No {typeof(ICollectionCaster).Name} registered for type {enumerableType.Name}");
    }

    public static TCollection Cast<TCollection, TItem>(IEnumerable<TItem?> items)
        where TCollection : IEnumerable<TItem?>
        where TItem : class
    {
        var caster = GetCaster(GetType<TCollection>());
        if (caster == null)
        {
            throw new InvalidOperationException($"No caster registered for type {typeof(TCollection).Name}");
        }
        var result = caster.Cast(items);
        return (TCollection)result;
    }


    private static Type GetType<T>()
    {
        var type = typeof(T);
        return type.IsGenericType ? type.GetGenericTypeDefinition() : typeof(System.Array);
    }
}

public static class EnumerableCasterTest
{
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();

        var listCaster = EnumerableCasterRegistry.GetCaster<List<string>>();
        sb.AppendLine($"Retrieved caster for List<>: {listCaster?.GetType().Name}");

        IEnumerable<string> numbers = ["a", "b", "c"];

        List<string> listItems = EnumerableCasterRegistry.Cast<List<string>, string>(numbers);
        List<string> listItems2 = listCaster?.Cast(numbers) as List<string>;
        sb.AppendLine($"List items: {string.Join(", ", listItems2)}");

        var arrayCaster = EnumerableCasterRegistry.GetCaster<string[]>();
        sb.AppendLine($"Retrieved caster for Array: {arrayCaster?.GetType().Name}");

        var arrayItems = EnumerableCasterRegistry.Cast<string[], string>(numbers);
        var arrayItems2 = arrayCaster?.Cast(numbers) as string[];
        sb.AppendLine($"Array items: {string.Join(", ", arrayItems2)}");


        return sb.ToString();
    }
}

public interface ICollectionCaster
{
    Type EnumerableType { get; }

    IEnumerable<TItem?> Cast<TItem>(IEnumerable<TItem?> items)
        where TItem : class;
}

public class EnumerableConverter : ICollectionCaster
{
    public Type EnumerableType { get; } = typeof(IEnumerable<>);

    IEnumerable<TItem?> ICollectionCaster.Cast<TItem>(IEnumerable<TItem?> items) where TItem : class
        => items ?? [];
}

public class ListCaster : ICollectionCaster
{
    public Type EnumerableType { get; } = typeof(List<>);

    IEnumerable<TItem?> ICollectionCaster.Cast<TItem>(IEnumerable<TItem?> items) where TItem : class
        => items as List<TItem?> ?? items?.ToList() ?? new List<TItem?>();
}

public class ArrayCaster : ICollectionCaster
{
    public Type EnumerableType { get; } = typeof(System.Array);

    IEnumerable<TItem?> ICollectionCaster.Cast<TItem>(IEnumerable<TItem?> items) where TItem : class
        => items as TItem?[] ?? items?.ToArray() ?? [];
}

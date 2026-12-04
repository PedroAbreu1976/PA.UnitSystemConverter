using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;
using PA.UnitSystemConverter.Demo.Model;
using System.Collections.Immutable;

namespace PA.UnitSystemConverter.Test;

public static class CollectionCasterTest
{
    public static void TestCollectionCaster()
    {
        ModelRecordToIModelTypeCaster modelCaster = new ();
        ArrayCaster<IModel> caster = new ();
        IModel?[]? modelArray =
            [
                new ModelRecord(
                    Distance: 10.0,
                    Temperature: 25.0f,
                    Distances: [1.0, 2.0, null ])
            ];
        Console.WriteLine(modelArray[0]);

        IModel b = modelArray[0]!;
        var a = b.Cast(modelCaster);

        modelArray = modelArray
            .Cast(modelCaster)
            .ToImperial()
            .CastBack(modelCaster)
            .CastCollection(caster);

        Console.WriteLine(modelArray?[0]);

    }
}

#region This needs to be moved to the core library

//public static class CollectionCasterExtensions
//{
//    public static TCollection CastCollection<TCollection, TItem>(
//        this IEnumerable<TItem?> items,
//        ICollectionCaster<TCollection, TItem> caster)
//        where TCollection : IEnumerable<TItem?>
//        where TItem : class
//        => caster.Cast(items);
//}

//public class EnumerableTypeCasterAttribute<TCollectionCaster>: Attribute
//    where TCollectionCaster : ICollectionCaster, new()
//{
//}

//public interface ICollectionCaster
//{
//    Type EnumerableType { get; }

//    IEnumerable Cast(IEnumerable items);
//}

//public interface ICollectionCaster<TCollection, TItem> : ICollectionCaster
//    where TCollection : IEnumerable<TItem?>
//    where TItem : class
//{
//    TCollection Cast(IEnumerable<TItem?> items);

//    IEnumerable ICollectionCaster.Cast(IEnumerable items) =>
//        Cast(items?.Cast<TItem?>() ?? []);

//}

//public class EnumerableCaster<TItem> : ICollectionCaster<IEnumerable<TItem?>, TItem>
//    where TItem : class
//{
//    public Type EnumerableType { get; } = typeof(IEnumerable<>);

//    public IEnumerable<TItem?> Cast(IEnumerable<TItem?> items)
//     => items ?? [];
//}

//public class ListCaster<TItem> : ICollectionCaster<List<TItem?>, TItem>
//    where TItem : class
//{
//    public Type EnumerableType { get; } = typeof(List<>);

//    public List<TItem?> Cast(IEnumerable<TItem?> items)
//        => items as List<TItem?> ?? items?.ToList() ?? [];
//}

//public class ArrayCaster<TItem> : ICollectionCaster<TItem?[] , TItem>
//    where TItem : class
//{
//    public Type EnumerableType { get; } = typeof(System.Array);

//    public TItem?[] Cast(IEnumerable<TItem?> items)
//        => items as TItem?[] ?? items?.ToArray() ?? [];
//}

#endregion

#region This can't go to the core library because it depends on System.Collections.Immutable (not available to .net standard)
// Maybe an extra libary can be created for this purpose, but it would be a bit overkill for now.
// PA.UnitSystemConverter.Core.NetCore8
// Not sure it can be done, because I would have to create the extension method when generating CollectionCasterExtensions
// I would have to find a way for the generator to find this classes

public class ImmutableArrayCaster<TItem> : ICollectionCaster<ImmutableArray<TItem?>, TItem>
    where TItem : class
{
    public Type EnumerableType { get; } = typeof(ImmutableArray<>);
    public ImmutableArray<TItem?> Cast(IEnumerable<TItem?> items)
        => items as ImmutableArray<TItem?>? ?? items?.ToImmutableArray() ?? [];
}

public class ImmutableListCaster<TItem> : ICollectionCaster<ImmutableList<TItem?>, TItem>
    where TItem : class
{
    public Type EnumerableType { get; } = typeof(ImmutableList<>);
    public ImmutableList<TItem?> Cast(IEnumerable<TItem?> items)
        => items as ImmutableList<TItem?> ?? items?.ToImmutableList() ?? [];
}

#endregion
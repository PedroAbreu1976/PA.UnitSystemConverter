using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests;

public class CasterExtensionsTests
{
    [Fact]
    public void Cast_EnumerableMapsItemsAndPreservesNulls()
    {
        var caster = new DummyCaster();
        IDummy?[] items = [new Dummy { Value = 1.8 }, null];

        var result = items.Cast<IDummy, Dummy>(caster).ToArray();

        Assert.Equal(2, result.Length);
        Assert.Equal(2.8, result[0]!.Value);
        Assert.Null(result[1]);
        Assert.Empty(CasterExtensions.Cast<IDummy, Dummy>((IEnumerable<IDummy?>?)null, caster));
        Assert.Equal(1, caster.CastCalls);
    }

    [Fact]
    public void CastBack_EnumerableMapsItemsAndPreservesNulls()
    {
        var caster = new DummyCaster();
        Dummy?[] items = [new Dummy { Value = 1.8 }, null];

        var result = items.CastBack<IDummy , Dummy>(caster).ToArray();

        Assert.Equal(2, result.Length);
        Assert.Equal(1.8, result[0]!.Value);
        Assert.Null(result[1]);
        Assert.Empty(CasterExtensions.CastBack<IDummy, Dummy>((IEnumerable<Dummy?>?)null, caster));
        Assert.Equal(1, caster.CastBackCalls);
    }

    [Fact]
    public void Cast_ScalarMapsItemAndReturnsNullForNullItem()
    {
        var caster = new DummyCaster();
        IDummy source = new Dummy { Value = 1.8 };

        var result = source.Cast<IDummy, Dummy>(caster);
        var nullResult = CasterExtensions.Cast<IDummy, Dummy>((IDummy?)null, caster);

        Assert.Equal(2.8, result!.Value);
        Assert.Null(nullResult);
        Assert.Equal(1, caster.CastCalls);
    }

    [Fact]
    public void CastBack_ScalarMapsItemAndReturnsNullForNullItem()
    {
        var caster = new DummyCaster();
        var source = new Dummy { Value = 1.8 };

        var result = source.CastBack<IDummy, Dummy>(caster);
        var nullResult = CasterExtensions.CastBack<IDummy, Dummy>((Dummy?)null, caster);

        Assert.Same(source, result);
        Assert.Null(nullResult);
        Assert.Equal(1, caster.CastBackCalls);
    }

    [Fact]
    public void CastCollection_DelegatesToCollectionCaster()
    {
        var items = new List<Dummy?> { new() { Value = 1.8 }, null };

        var result = items.CastCollection<List<Dummy?>, Dummy>(new ListCaster<Dummy>());

        Assert.Equal(2, result.Count);
        Assert.Same(items[0], result[0]);
        Assert.Null(result[1]);
    }

    [Fact]
    public void CastMethods_ThrowWhenCasterIsNull()
    {
        IDummy?[] dummy = [new Dummy()];
        Dummy?[] dummies = [new Dummy()];
        Dummy?[] collectionItems = [new Dummy()];
        var person = new Dummy();

        Assert.Throws<ArgumentNullException>(() => dummy.Cast<IDummy, Dummy>(null!));
        Assert.Throws<ArgumentNullException>(() => dummies.CastBack<IDummy, Dummy>(null!));
        Assert.Throws<ArgumentNullException>(() => person.Cast<IDummy, Dummy>(null!));
        Assert.Throws<ArgumentNullException>(() => person.CastBack<IDummy, Dummy>(null!));
        Assert.Throws<ArgumentNullException>(() => collectionItems.CastCollection<List<Dummy?>, Dummy>(null!));
    }

    private sealed class Dummy : IDummy, IConvertible<Dummy>
    {
        public double Value { get; set; }

        Dummy IConvertible<Dummy>.ToImperial() => throw new NotImplementedException();
        Dummy IConvertible<Dummy>.ToMetric() => throw new NotImplementedException();
        Dummy IConvertible<Dummy>.ToOriginal() => throw new NotImplementedException();
    }

    private sealed class DummyCaster : ITypeCaster<IDummy, Dummy>
    {
        public int CastCalls { get; private set; }
        public int CastBackCalls { get; private set; }

        public Dummy Cast(IDummy source)
        {
            CastCalls++;
            return new Dummy { Value = source.Value + 1 };
        }

        public IDummy CastBack(Dummy target)
        {
            CastBackCalls++;
            return target;
        }
    }

    private interface IDummy
    {
        double Value { get; }
    }
}

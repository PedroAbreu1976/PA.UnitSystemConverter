using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests;

public class ConverterRecordExtensionsTests
{
    [Fact]
    public void EnumerableConversions_ConvertItemsAndPreserveNulls()
    {
        IEnumerable<Dummy?> items = [new Dummy(1), null, new Dummy(2)];

        var originalResult = items.ToOriginal().ToArray();
        var metricResult = items.ToMetric().ToArray();
        var imperialResult = items.ToImperial().ToArray();

        Assert.Equal(new int?[] { 101, null, 102 }, originalResult.Select(item => item?.Value));
        Assert.Equal(new int?[] { 11, null, 12 }, metricResult.Select(item => item?.Value));
        Assert.Equal(new int?[] { 21, null, 22 }, imperialResult.Select(item => item?.Value));
        Assert.Equal(1, ((Dummy)items.First()!).ToOriginalCalls);
        Assert.Equal(1, ((Dummy)items.First()!).ToMetricCalls);
        Assert.Equal(1, ((Dummy)items.First()!).ToImperialCalls);
    }

    [Fact]
    public void EnumerableConversions_ReturnEmptySequenceWhenInputIsNull()
    {
        IEnumerable<Dummy>? items = null;

        Assert.Empty(items.ToOriginal());
        Assert.Empty(items.ToMetric());
        Assert.Empty(items.ToImperial());
    }

    [Fact]
    public void ArrayConversions_CreateConvertedArraysAndReturnNullForNullInput()
    {
        Dummy[] metricItems = [new Dummy(1), new Dummy(2)];
        Dummy[] imperialItems = [new Dummy(3), new Dummy(4)];
        Dummy[]? nullItems = null;

        var metricResult = metricItems.ToMetric();
        var imperialResult = imperialItems.ToImperial();

        Assert.NotSame(metricItems, metricResult);
        Assert.Equal(new[] { 11, 12 }, metricResult!.Select(item => item.Value));
        Assert.Equal(new[] { 23, 24 }, imperialResult!.Select(item => item.Value));
        Assert.Equal(1, metricItems[0].ToMetricCalls);
        Assert.Equal(1, imperialItems[0].ToImperialCalls);
        Assert.Null(nullItems.ToMetric());
        Assert.Null(nullItems.ToImperial());
    }

    [Fact]
    public void ListConversions_CreateConvertedListsAndReturnNullForNullInput()
    {
        IList<Dummy> metricItems = new List<Dummy> { new(1), new(2) };
        IList<Dummy> imperialItems = new List<Dummy> { new(3), new(4) };
        IList<Dummy> nullItems = null!;

        var metricResult = metricItems.ToMetric();
        var imperialResult = imperialItems.ToImperial();

        Assert.NotSame(metricItems, metricResult);
        Assert.Equal(new[] { 11, 12 }, metricResult!.Select(item => item.Value));
        Assert.Equal(new[] { 23, 24 }, imperialResult!.Select(item => item.Value));
        Assert.Equal(1, metricItems[0].ToMetricCalls);
        Assert.Equal(1, imperialItems[0].ToImperialCalls);
        Assert.Null(nullItems.ToMetric());
        Assert.Null(nullItems.ToImperial());
    }

    private sealed record Dummy(int value) : IConvertibleRecord<Dummy>
    {
        public int Value { get; } = value;
        public int ToOriginalCalls { get; private set; }
        public int ToMetricCalls { get; private set; }
        public int ToImperialCalls { get; private set; }

        public Dummy ToOriginal()
        {
            ToOriginalCalls++;
            return new Dummy(Value + 100);
        }

        public Dummy ToMetric()
        {
            ToMetricCalls++;
            return new Dummy(Value + 10);
        }

        public Dummy ToImperial()
        {
            ToImperialCalls++;
            return new Dummy(Value + 20);
        }
    }
}

using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests;

public class ConverterClassExtensionsTests
{
    [Fact]
    public void ConversionMethods_ConvertEachNonNullItemAndReturnOriginalEnumerable()
    {
        Dummy?[] items = [new(), null, new()];

        var originalResult = items.ToOriginal();
        var metricResult = items.ToMetric();
        var imperialResult = items.ToImperial();

        Assert.Same(items, originalResult);
        Assert.Same(items, metricResult);
        Assert.Same(items, imperialResult);
        foreach (var item in items)
        {
            if (item is null)
            {
                continue;
            }

            Assert.Equal(1, item.ToOriginalCalls);
            Assert.Equal(1, item.ToMetricCalls);
            Assert.Equal(1, item.ToImperialCalls);
        }
    }

    [Fact]
    public void ConversionMethods_ReturnNullWhenEnumerableIsNull()
    {
        IEnumerable<Dummy>? items = null;

        Assert.Null(items.ToOriginal());
        Assert.Null(items.ToMetric());
        Assert.Null(items.ToImperial());
    }

    [Fact]
    public void ToMetric_ConvertsAllItemsAtParallelThreshold()
    {
        Dummy[] items = Enumerable.Range(0, 100).Select(_ => new Dummy()).ToArray();

        var result = items.ToMetric();

        Assert.Same(items, result);
        Assert.All(items, item => Assert.Equal(1, item.ToMetricCalls));
    }

    private sealed class Dummy : IConvertibleClass<Dummy>
    {
        private int _toOriginalCalls;
        private int _toMetricCalls;
        private int _toImperialCalls;

        public int ToOriginalCalls => Volatile.Read(ref _toOriginalCalls);
        public int ToMetricCalls => Volatile.Read(ref _toMetricCalls);
        public int ToImperialCalls => Volatile.Read(ref _toImperialCalls);

        public Dummy ToOriginal()
        {
            Interlocked.Increment(ref _toOriginalCalls);
            return this;
        }

        public Dummy ToMetric()
        {
            Interlocked.Increment(ref _toMetricCalls);
            return this;
        }

        public Dummy ToImperial()
        {
            Interlocked.Increment(ref _toImperialCalls);
            return this;
        }
    }
}

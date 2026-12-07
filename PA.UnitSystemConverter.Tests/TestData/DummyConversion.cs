using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Core.Tests.TestData;

public class DummyConversion : IConversion
{
    public double Factor => 1;

    public double Offset => 0;

    public string MetricUnit => "Metric Dummy";

    public string ImperialUnit => "Imperial Dummy";

    public string MetricUnitSymbol => "md";

    
    public string ImperialUnitSymbol => "id";
}

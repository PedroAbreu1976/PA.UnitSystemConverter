namespace PA.UnitSystemConverter.Core;

public interface IConversion
{
    double Factor { get; }
    double Offset { get; }
    string MetricUnit { get; }
    string ImperialUnit { get; }
    string MetricUnitSymbol { get; }
    string ImperialUnitSymbol { get; }
}

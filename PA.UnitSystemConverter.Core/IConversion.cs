namespace PA.UnitSystemConverter.Core;

/// <summary>
/// Defines a conversion where the imperial value is the metric value multiplied by
/// <see cref="Factor"/> and then increased by <see cref="Offset"/>.
/// </summary>
public interface IConversion
{
    double Factor { get; }
    double Offset { get; }
    string MetricUnit { get; }
    string ImperialUnit { get; }
    string MetricUnitSymbol { get; }
    string ImperialUnitSymbol { get; }
}

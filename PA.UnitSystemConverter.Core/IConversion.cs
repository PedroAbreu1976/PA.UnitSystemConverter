namespace PA.UnitSystemConverter.Core;

/// <summary>
/// Defines a conversion where the imperial value is the metric value multiplied by
/// <see cref="Factor"/> and then increased by <see cref="Offset"/>.
/// </summary>
public interface IConversion
{
    /// <summary>Gets the factor used to convert a metric value to an imperial value.</summary>
    double Factor { get; }
    /// <summary>Gets the offset added after multiplying the metric value by <see cref="Factor"/>.</summary>
    double Offset { get; }
    /// <summary>Gets the metric unit's display name.</summary>
    string MetricUnit { get; }
    /// <summary>Gets the imperial unit's display name.</summary>
    string ImperialUnit { get; }
    /// <summary>Gets the metric unit's symbol.</summary>
    string MetricUnitSymbol { get; }
    /// <summary>Gets the imperial unit's symbol.</summary>
    string ImperialUnitSymbol { get; }
}

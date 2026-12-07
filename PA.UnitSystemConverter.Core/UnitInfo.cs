namespace PA.UnitSystemConverter.Core;

/// <summary>Describes a unit's system, display name, and symbol.</summary>
/// <param name="unitSystem">The unit system to which the unit belongs.</param>
/// <param name="name">The unit's display name.</param>
/// <param name="symbol">The unit's symbol.</param>
public class UnitInfo(UnitSystem unitSystem, string name, string symbol)
{
    /// <summary>Gets the unit system to which this unit belongs.</summary>
    public UnitSystem UnitSystem { get; } = unitSystem;
    /// <summary>Gets the unit's display name.</summary>
    public string Name { get; } = name;
    /// <summary>Gets the unit's symbol.</summary>
    public string Symbol { get; } = symbol;
}

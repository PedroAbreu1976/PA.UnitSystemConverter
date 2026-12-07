namespace PA.UnitSystemConverter.Core;

/// <summary>Describes the unit-system representation currently applied to a value.</summary>
public enum UnitSystemStatus
{
    /// <summary>The value is expressed in metric units.</summary>
    Metric,
    /// <summary>The value is expressed in imperial units.</summary>
    Imperial,
    /// <summary>The value retains its original unit system.</summary>
    Original,
}

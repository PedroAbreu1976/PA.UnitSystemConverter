namespace PA.UnitSystemConverter.Core;

/// <summary>Defines unit-system conversions for a self-typed value.</summary>
/// <typeparam name="TSelf">The type returned by each conversion operation.</typeparam>
public interface IConvertible<TSelf>
{
    /// <summary>Converts this value to the metric unit system.</summary>
    /// <returns>The value expressed in metric units.</returns>
    TSelf ToMetric();
    /// <summary>Converts this value to the imperial unit system.</summary>
    /// <returns>The value expressed in imperial units.</returns>
    TSelf ToImperial();
    /// <summary>Restores this value to its original unit system.</summary>
    /// <returns>The value expressed in its original units.</returns>
    TSelf ToOriginal();
}

/// <summary>Identifies a self-converting reference type.</summary>
/// <typeparam name="TSelf">The implementing class type.</typeparam>
public interface IConvertibleClass<TSelf> : IConvertible<TSelf>
{
}

/// <summary>Identifies a self-converting record type.</summary>
/// <typeparam name="TSelf">The implementing record type.</typeparam>
public interface IConvertibleRecord<TSelf> : IConvertible<TSelf>
{
}

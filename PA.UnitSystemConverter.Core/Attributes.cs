using System;

namespace PA.UnitSystemConverter.Core;

/// <summary>
/// Marks a class as convertible between unit systems.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class ConvertibleAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertibleAttribute"/> class using the metric unit system.
    /// </summary>
    public ConvertibleAttribute()
        : this(UnitSystem.Metric)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertibleAttribute"/> class using the specified unit system.
    /// </summary>
    /// <param name="defaultUnitSystem">The default unit system for the convertible class.</param>
    public ConvertibleAttribute(UnitSystem defaultUnitSystem)
    {
        DefaultUnitSystem = defaultUnitSystem;
    }

    /// <summary>
    /// Gets the default unit system for the convertible class.
    /// </summary>
    public UnitSystem DefaultUnitSystem { get; }
}

/// <summary>
/// Marks a property, field, or parameter whose value uses the specified conversion type.
/// </summary>
/// <typeparam name="T">The conversion type applied to the value.</typeparam>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertibleValueAttribute<T> : Attribute
    where T : IConversion, new()
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertibleValueAttribute{T}"/> class using the metric unit system.
    /// </summary>
    public ConvertibleValueAttribute()
        : this(UnitSystem.Metric)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertibleValueAttribute{T}"/> class using the specified unit system.
    /// </summary>
    /// <param name="defaultUnitSystem">The default unit system for the value.</param>
    public ConvertibleValueAttribute(UnitSystem defaultUnitSystem)
    {
        DefaultUnitSystem = defaultUnitSystem;
    }

    /// <summary>
    /// Gets the conversion type used for the value.
    /// </summary>
    public Type ConversionType => typeof(T);

    /// <summary>
    /// Gets the default unit system for the value.
    /// </summary>
    public UnitSystem DefaultUnitSystem { get; }
}

/// <summary>
/// Marks a collection whose values use the specified conversion type.
/// </summary>
/// <typeparam name="T">The conversion type applied to each value in the collection.</typeparam>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertibleValueCollectionAttribute<T> : Attribute
    where T : IConversion, new()
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertibleValueCollectionAttribute{T}"/> class using the metric unit system.
    /// </summary>
    public ConvertibleValueCollectionAttribute()
        : this(UnitSystem.Metric)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConvertibleValueCollectionAttribute{T}"/> class using the specified unit system.
    /// </summary>
    /// <param name="defaultUnitSystem">The default unit system for the collection values.</param>
    public ConvertibleValueCollectionAttribute(UnitSystem defaultUnitSystem)
    {
        DefaultUnitSystem = defaultUnitSystem;
    }

    /// <summary>
    /// Gets the conversion type used for the collection values.
    /// </summary>
    public Type ConversionType => typeof(T);

    /// <summary>
    /// Gets the default unit system for the collection values.
    /// </summary>
    public UnitSystem DefaultUnitSystem { get; }
}

/// <summary>
/// Marks a collection as convertible between unit systems.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertibleCollectionAttribute : Attribute
{
}

/// <summary>
/// Marks a property, field, or parameter for conversion.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertiblePropertyAttribute : Attribute
{
}

/// <summary>
/// Specifies the type caster used to convert a property, field, or parameter.
/// </summary>
/// <typeparam name="TCaster">The type caster implementation.</typeparam>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class TypeCasterAttribute<TCaster> : Attribute
    where TCaster : ITypeCaster, new()
{
}

/// <summary>
/// Specifies the collection type caster used to convert a collection value.
/// </summary>
/// <typeparam name="TCollectionCaster">The collection caster implementation.</typeparam>
public class CollectionTypeCasterAttribute<TCollectionCaster> : Attribute
    where TCollectionCaster : ICollectionCaster, new()
{
}
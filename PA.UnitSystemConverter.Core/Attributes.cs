using System;

namespace PA.UnitSystemConverter.Core;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class ConvertibleAttribute : Attribute
{
    public ConvertibleAttribute()
        : this(UnitSystem.Metric)
    {
    }

    public ConvertibleAttribute(UnitSystem defaultUnitSystem)
    {
        DefaultUnitSystem = defaultUnitSystem;
    }

    public UnitSystem DefaultUnitSystem { get; } 
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertibleValueAttribute<T> : Attribute
    where T : IConversion, new()
{
    public ConvertibleValueAttribute()
        : this(UnitSystem.Metric)
    {
    }

    public ConvertibleValueAttribute(UnitSystem defaultUnitSystem)
    {
        DefaultUnitSystem = defaultUnitSystem;
    }

    public Type ConversionType => typeof(T);
    public UnitSystem DefaultUnitSystem { get; } 
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertibleValueCollectionAttribute<T> : Attribute
    where T : IConversion, new()
{
    public ConvertibleValueCollectionAttribute()
        : this(UnitSystem.Metric)
    {
    }

    public ConvertibleValueCollectionAttribute(UnitSystem defaultUnitSystem)
    {
        DefaultUnitSystem = defaultUnitSystem;
    }

    public Type ConversionType => typeof(T);
    public UnitSystem DefaultUnitSystem { get; } 
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertibleCollectionAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertibleCollectionAttribute<TCaster> : Attribute
    where TCaster : ICollectionCaster, new()
{
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertiblePropertyAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public class ConvertiblePropertyAttribute<TCaster> : Attribute
    where TCaster : ITypeCaster, new()
{
}
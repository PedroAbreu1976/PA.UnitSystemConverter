using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests.Model;

public partial class Room : IRoom, IConvertibleClass<Room>
{
    public double Area { get; set; }
    public float? Temperature { get; set; }
    public double DummyValue { get; set; }
    public IPerson? Occupant { get; set; }

    #region Generate code for IConvertibleClass<Room>

    private static readonly SquareMeterToSquareFootConversion _SquareMeterToSquareFootConversion = ConversionRegistry.GetConversion<SquareMeterToSquareFootConversion>();
    private static readonly CelsiusToFahrenheitConversion _CelsiusToFahrenheitConversion = ConversionRegistry.GetConversion<CelsiusToFahrenheitConversion>();
    private static readonly DummyConversion _DummyConversion = ConversionRegistry.GetConversion<DummyConversion>();
    private static readonly PersonCaster _PersonCaster = new();
    private UnitSystemStatus _UnitSystemStatus = UnitSystemStatus.Original;
    private UnitInfo _AreaUnits = ((UnitSystem)0).GetInfo(_SquareMeterToSquareFootConversion);
    private UnitInfo _TemperatureUnits = ((UnitSystem)0).GetInfo(_CelsiusToFahrenheitConversion);
    private UnitInfo _DummyValueUnits = ((UnitSystem)0).GetInfo(_DummyConversion);


    public UnitSystemStatus GetUnitSystemStatus()
    {
        return _UnitSystemStatus;
    }

    public UnitInfo GetAreaUnits()
    {
        return _AreaUnits;
    }

    public UnitInfo GetTemperatureUnits()
    {
        return _TemperatureUnits;
    }

    public UnitInfo GetDummyValueUnits()
    {
        return _DummyValueUnits;
    }

    public Room ToMetric()
    {

        Area = _AreaUnits.UnitSystem.ToMetric(Area, _SquareMeterToSquareFootConversion);
        Temperature = _TemperatureUnits.UnitSystem.ToMetric(Temperature, _CelsiusToFahrenheitConversion);
        DummyValue = _DummyValueUnits.UnitSystem.ToMetric(DummyValue, _DummyConversion);
        _AreaUnits = UnitSystem.Metric.GetInfo(_SquareMeterToSquareFootConversion);
        _TemperatureUnits = UnitSystem.Metric.GetInfo(_CelsiusToFahrenheitConversion);
        _DummyValueUnits = UnitSystem.Metric.GetInfo(_DummyConversion);

        _PersonCaster.Cast(Occupant)?.ToMetric();
        _UnitSystemStatus = UnitSystemStatus.Metric;
        return this;
    }

    public Room ToImperial()
    {

        Area = _AreaUnits.UnitSystem.ToImperial(Area, _SquareMeterToSquareFootConversion);
        Temperature = _TemperatureUnits.UnitSystem.ToImperial(Temperature, _CelsiusToFahrenheitConversion);
        DummyValue = _DummyValueUnits.UnitSystem.ToImperial(DummyValue, _DummyConversion);
        _AreaUnits = UnitSystem.Imperial.GetInfo(_SquareMeterToSquareFootConversion);
        _TemperatureUnits = UnitSystem.Imperial.GetInfo(_CelsiusToFahrenheitConversion);
        _DummyValueUnits = UnitSystem.Imperial.GetInfo(_DummyConversion);

        _PersonCaster.Cast(Occupant)?.ToImperial();
        _UnitSystemStatus = UnitSystemStatus.Imperial;
        return this;
    }

    public Room ToOriginal()
    {

        Area = _AreaUnits.UnitSystem.ToMetric(Area, _SquareMeterToSquareFootConversion);
        Temperature = _TemperatureUnits.UnitSystem.ToMetric(Temperature, _CelsiusToFahrenheitConversion);
        DummyValue = _DummyValueUnits.UnitSystem.ToMetric(DummyValue, _DummyConversion);
        _AreaUnits = UnitSystem.Metric.GetInfo(_SquareMeterToSquareFootConversion);
        _TemperatureUnits = UnitSystem.Metric.GetInfo(_CelsiusToFahrenheitConversion);
        _DummyValueUnits = UnitSystem.Metric.GetInfo(_DummyConversion);

        _PersonCaster.Cast(Occupant)?.ToOriginal();
        _UnitSystemStatus = UnitSystemStatus.Original;
        return this;
    }

    #endregion
}

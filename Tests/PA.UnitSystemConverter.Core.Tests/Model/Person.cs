using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests.Model;

[Convertible]
public partial class Person : IPerson, IConvertibleClass<Person>
{
    [ConvertibleValue<MeterToFeetConversion>]
    public double Height { get; set; }
    [ConvertibleValue<KilogramToPoundConversion>]
    public double Weight { get; set; }

    #region Generate code for IConvertibleClass<Person>

    private static readonly MeterToFeetConversion _MeterToFeetConversion = ConversionRegistry.GetConversion<MeterToFeetConversion>();
    private static readonly KilogramToPoundConversion _KilogramToPoundConversion = ConversionRegistry.GetConversion<KilogramToPoundConversion>();
    private UnitSystemStatus _UnitSystemStatus = UnitSystemStatus.Original;
    private UnitInfo _HeightUnits = ((UnitSystem)0).GetInfo(_MeterToFeetConversion);
    private UnitInfo _WeightUnits = ((UnitSystem)0).GetInfo(_KilogramToPoundConversion);


    public UnitSystemStatus GetUnitSystemStatus()
    {
        return _UnitSystemStatus;
    }

    public UnitInfo GetHeightUnits()
    {
        return _HeightUnits;
    }

    public UnitInfo GetWeightUnits()
    {
        return _WeightUnits;
    }

    public Person ToMetric()
    {

        Height = _HeightUnits.UnitSystem.ToMetric(Height, _MeterToFeetConversion);
        Weight = _WeightUnits.UnitSystem.ToMetric(Weight, _KilogramToPoundConversion);
        _HeightUnits = UnitSystem.Metric.GetInfo(_MeterToFeetConversion);
        _WeightUnits = UnitSystem.Metric.GetInfo(_KilogramToPoundConversion);


        _UnitSystemStatus = UnitSystemStatus.Metric;
        return this;
    }

    public Person ToImperial()
    {

        Height = _HeightUnits.UnitSystem.ToImperial(Height, _MeterToFeetConversion);
        Weight = _WeightUnits.UnitSystem.ToImperial(Weight, _KilogramToPoundConversion);
        _HeightUnits = UnitSystem.Imperial.GetInfo(_MeterToFeetConversion);
        _WeightUnits = UnitSystem.Imperial.GetInfo(_KilogramToPoundConversion);


        _UnitSystemStatus = UnitSystemStatus.Imperial;
        return this;
    }

    public Person ToOriginal()
    {

        Height = _HeightUnits.UnitSystem.ToMetric(Height, _MeterToFeetConversion);
        Weight = _WeightUnits.UnitSystem.ToMetric(Weight, _KilogramToPoundConversion);
        _HeightUnits = UnitSystem.Metric.GetInfo(_MeterToFeetConversion);
        _WeightUnits = UnitSystem.Metric.GetInfo(_KilogramToPoundConversion);


        _UnitSystemStatus = UnitSystemStatus.Original;
        return this;
    }

    #endregion
}

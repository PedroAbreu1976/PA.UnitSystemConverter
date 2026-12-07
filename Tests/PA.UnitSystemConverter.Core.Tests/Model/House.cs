using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

namespace PA.UnitSystemConverter.Core.Tests.Model;

public partial class House : IConvertibleClass<House>
{
    public IEnumerable<Room?>? Rooms { get; set; }

    public IEnumerable<double?>? DistanceToCoffeshops { get; set; }

    public Person? Landlord { get; set; }

    #region Generate code for IConvertibleClass<House>

    private static readonly KilometerToMileConversion _KilometerToMileConversion = ConversionRegistry.GetConversion<KilometerToMileConversion>();
    private static readonly RoomCaster _RoomCaster = new();
    private static readonly EnumerableCaster<IRoom> _EnumerableCaster = new();
    private UnitSystemStatus _UnitSystemStatus = UnitSystemStatus.Original;
    private UnitInfo _DistanceToCoffeshopsUnits = ((UnitSystem)0).GetInfo(_KilometerToMileConversion);


    public UnitSystemStatus GetUnitSystemStatus()
    {
        return _UnitSystemStatus;
    }

    public UnitInfo GetDistanceToCoffeshopsUnits()
    {
        return _DistanceToCoffeshopsUnits;
    }

    public House ToMetric()
    {

        DistanceToCoffeshops = _DistanceToCoffeshopsUnits.UnitSystem.ToMetric(DistanceToCoffeshops, _KilometerToMileConversion);
        _DistanceToCoffeshopsUnits = UnitSystem.Metric.GetInfo(_KilometerToMileConversion);
        Rooms.Cast(_RoomCaster).ToMetric();
        Landlord?.ToMetric();
        _UnitSystemStatus = UnitSystemStatus.Metric;
        return this;
    }

    public House ToImperial()
    {

        DistanceToCoffeshops = _DistanceToCoffeshopsUnits.UnitSystem.ToImperial(DistanceToCoffeshops, _KilometerToMileConversion);
        _DistanceToCoffeshopsUnits = UnitSystem.Imperial.GetInfo(_KilometerToMileConversion);
        Rooms.Cast(_RoomCaster).ToImperial();
        Landlord?.ToImperial();
        _UnitSystemStatus = UnitSystemStatus.Imperial;
        return this;
    }

    public House ToOriginal()
    {

        DistanceToCoffeshops = _DistanceToCoffeshopsUnits.UnitSystem.ToMetric(DistanceToCoffeshops, _KilometerToMileConversion);
        _DistanceToCoffeshopsUnits = UnitSystem.Metric.GetInfo(_KilometerToMileConversion);
        Rooms.Cast(_RoomCaster).ToOriginal();
        Landlord?.ToOriginal();
        _UnitSystemStatus = UnitSystemStatus.Original;
        return this;
    }

    #endregion
}

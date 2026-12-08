using PA.UnitSystemConverter.Demo.Nuget.Model.Classes;

namespace PA.UnitSystemConverter.Demo.Nuget.Model;

public interface IRoom
{
    double Area { get; }
    float? Temperature { get; }
    double DummyValue { get; }
    IPerson? Occupant { get; }
}

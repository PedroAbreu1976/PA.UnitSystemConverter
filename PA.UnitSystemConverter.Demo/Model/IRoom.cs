using PA.UnitSystemConverter.Demo.Model.Classes;

namespace PA.UnitSystemConverter.Demo.Model;

public interface IRoom
{
    double Area { get; }
    float? Temperature { get; }
    double DummyValue { get; }
    IPerson? Occupant { get; }
}

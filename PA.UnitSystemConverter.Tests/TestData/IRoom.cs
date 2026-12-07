using PA.UnitSystemConverter.Core.Tests.TestData.Classes;

namespace PA.UnitSystemConverter.Core.Tests.TestData;

public interface IRoom
{
    double Area { get; }
    float? Temperature { get; }
    double DummyValue { get; }
    IPerson? Occupant { get; }
}

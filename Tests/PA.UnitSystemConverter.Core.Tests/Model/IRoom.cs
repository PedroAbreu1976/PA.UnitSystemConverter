namespace PA.UnitSystemConverter.Core.Tests.Model;

public interface IRoom
{
    double Area { get; }
    float? Temperature { get; }
    double DummyValue { get; }
    IPerson? Occupant { get; }
}

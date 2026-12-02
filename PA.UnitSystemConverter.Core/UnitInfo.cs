namespace PA.UnitSystemConverter.Core;

public class UnitInfo(UnitSystem unitSystem, string name, string symbol)
{
    public UnitSystem UnitSystem { get; } = unitSystem;
    public string Name { get; } = name;
    public string Symbol { get; } = symbol;
}

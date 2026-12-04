namespace PA.UnitSystemConverter.Models;

internal class TypeName(string fullName, string name)
{
    public string Name { get; } = name;
    public string FullName { get; } = fullName;
}

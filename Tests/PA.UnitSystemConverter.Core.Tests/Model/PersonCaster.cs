namespace PA.UnitSystemConverter.Core.Tests.Model;

public class PersonCaster : ITypeCaster<IPerson?, Person?>
{
    public Person? Cast(IPerson? source) => source as Person;

    public IPerson? CastBack(Person? target) => target;

}

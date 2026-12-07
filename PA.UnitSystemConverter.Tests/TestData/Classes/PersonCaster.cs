using PA.UnitSystemConverter.Core;
namespace PA.UnitSystemConverter.Core.Tests.TestData.Classes;

public class PersonCaster : ITypeCaster<IPerson?, Person?>
{
    public Person? Cast(IPerson? source) => source as Person;

    public IPerson? CastBack(Person? target) => target;

}

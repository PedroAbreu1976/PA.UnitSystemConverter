using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Demo.Nuget.Model.Records;

public class RoomCaster : ITypeCaster<IRoom?, Room?>
{
    public Room? Cast(IRoom? source) => source as Room;

    public IRoom? CastBack(Room? target) => target;

}

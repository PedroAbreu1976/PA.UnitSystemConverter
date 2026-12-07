namespace PA.UnitSystemConverter.Core.Tests.Model;

public class RoomCaster : ITypeCaster<IRoom?, Room?>
{
    public Room? Cast(IRoom? source) => source as Room;

    public IRoom? CastBack(Room? target) => target;

}

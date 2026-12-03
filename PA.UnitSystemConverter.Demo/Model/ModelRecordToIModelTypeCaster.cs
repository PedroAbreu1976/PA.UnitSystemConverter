using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Demo.Model;


public class ModelRecordToIModelTypeCaster : TypeCaster<IModel?, ModelRecord?>
{
    public override ModelRecord? Cast(IModel? source)
    {
        return source as ModelRecord;
    }
    public override IModel? CastBack(ModelRecord? target)
    {
        return target;
    }
}

public class ModelClassToIModelTypeCaster : TypeCaster<IModel?, ModelClass?>
{
    public override ModelClass? Cast(IModel? source)
    {
        return source as ModelClass;
    }
    public override IModel? CastBack(ModelClass? target)
    {
        return target;
    }
}

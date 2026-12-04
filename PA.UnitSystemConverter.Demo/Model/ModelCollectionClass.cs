using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Demo.Model;

[Convertible]
public partial class ModelCollectionClass 
{
    [ConvertibleCollection]
    public IEnumerable<ModelClass> Tests { get; set; }

    //[ConvertibleProperty<ModelClassToIModelTypeCaster>]
    [ConvertibleProperty]
    public ModelClass MyModel { get; set; }
    public string Type => "Class";
}

using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Demo.Model;
using PA.UnitSystemConverter.Test;

ConversionRegistry.RegisterConversion(new DummyConversion());

Console.WriteLine(typeof(TypeCasterAttribute<>).FullName);

Console.WriteLine(EnumerableCasterTest.Run());

var modelCollectionClass = new ModelCollectionClass
{
    Tests = 
    [
        new ModelClass
        {
            Distance = 10.0,
            Temperature = 25.0f,
            Distances = new List<double?> { 1.0, 2.0, null }
        }
    ],
    MyModel = new ModelClass
    {
        Distance = 5.0,
        Temperature = 20.0f,
        Distances = new List<double?> { 0.5, 1.0, null }
    }
};
Console.WriteLine("==============================================");
Console.WriteLine($"Type: {modelCollectionClass.Type}");
Console.WriteLine("==============================================");
LogModel(modelCollectionClass.Tests.First(), UnitSystemStatus.Original);
modelCollectionClass = modelCollectionClass.ToImperial();
LogModel(modelCollectionClass.Tests.First(), UnitSystemStatus.Imperial);
modelCollectionClass = modelCollectionClass.ToMetric();
LogModel(modelCollectionClass.Tests.First(), UnitSystemStatus.Metric);
modelCollectionClass = modelCollectionClass.ToOriginal();
LogModel(modelCollectionClass.Tests.First(), UnitSystemStatus.Original);


var modelCollectionRecord = new ModelCollectionRecord(
    Tests:
    [
        new ModelRecord(
            Distance: 10.0,
            Temperature: 25.0f,
            Distances: new List<double?> { 1.0, 2.0, null }
        ),
    ],
    MyModel: new ModelRecord(
        Distance: 5.0,
        Temperature: 20.0f,
        Distances: new List<double?> { 0.5, 1.0, null }
    )
);
Console.WriteLine("==============================================");
Console.WriteLine("==============================================");
Console.WriteLine($"Type: {modelCollectionRecord.Type}");
Console.WriteLine("==============================================");
LogModel(modelCollectionRecord.Tests.First(), UnitSystemStatus.Original);
modelCollectionRecord = modelCollectionRecord.ToImperial();
LogModel(modelCollectionRecord.Tests.First(), UnitSystemStatus.Imperial);
modelCollectionRecord = modelCollectionRecord.ToMetric();
LogModel(modelCollectionRecord.Tests.First(), UnitSystemStatus.Metric);
modelCollectionRecord = modelCollectionRecord.ToOriginal();
LogModel(modelCollectionRecord.Tests.First(), UnitSystemStatus.Original);

//// Register
//TypeCasterRegistry.RegisterCaster<IModel, ModelClass>(new ModelClassTypeCaster());

//// Initial Property
//var listIModel = modelCollectionClass.Tests.Cast<IModel>().ToList();

//// Define casters
//var modelTypeCaster = TypeCasterRegistry.GetCaster<IModel, ModelClass>();
//var enumerableConverter = EnumerableCasterRegistry.GetCaster<List<IModel>>();

//// Convert to IEnumerable<ModelClass>
//var enumerableModelClass = listIModel.Select(modelTypeCaster.Cast);

//// Operate on IEnumerable<ModelClass>

//// Convert back to IEnumerable<IModel>
//var enumerableIModel = enumerableModelClass.Select(modelTypeCaster.CastBack);
//// Convert back to List<IModel>
//var listModelClass = enumerableConverter?.Cast(enumerableIModel) as List<IModel>;
//Console.WriteLine($"List<IModel>: {string.Join(", ", listModelClass.Select(x=>x.Distance))}");





void LogModel(IModel model, UnitSystemStatus unitSystemStatus)
{
    Console.WriteLine($"----- {unitSystemStatus} --------");
    Console.WriteLine($"Distance: {model.Distance}");
        Console.WriteLine($"Temperature: {model.Temperature}");
        Console.WriteLine($"Distances: {string.Join(", ", model.Distances)}");
    Console.WriteLine("-------------------------------");
}


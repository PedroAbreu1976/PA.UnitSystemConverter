using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Demo.Model;
using PA.UnitSystemConverter.Test;

ConversionRegistry.RegisterConversion(new DummyConversion());

CollectionCasterTest.TestCollectionCaster();

//LogClass();
//LogRecord();

void LogRecord()
{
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

    Console.WriteLine($"Type: {modelCollectionRecord.Type}");
    Console.WriteLine("----------------------------------------------");
    LogModel(modelCollectionRecord.Tests.First(), UnitSystemStatus.Original);
    modelCollectionRecord = modelCollectionRecord.ToImperial();
    LogModel(modelCollectionRecord.Tests.First(), UnitSystemStatus.Imperial);
    modelCollectionRecord = modelCollectionRecord.ToMetric();
    LogModel(modelCollectionRecord.Tests.First(), UnitSystemStatus.Metric);
    modelCollectionRecord = modelCollectionRecord.ToOriginal();
    LogModel(modelCollectionRecord.Tests.First(), UnitSystemStatus.Original);
}

void LogClass()
{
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
    Console.WriteLine("----------------------------------------------");
    LogModel(modelCollectionClass.Tests.First(), UnitSystemStatus.Original);
    modelCollectionClass = modelCollectionClass.ToImperial();
    LogModel(modelCollectionClass.Tests.First(), UnitSystemStatus.Imperial);
    modelCollectionClass = modelCollectionClass.ToMetric();
    LogModel(modelCollectionClass.Tests.First(), UnitSystemStatus.Metric);
    modelCollectionClass = modelCollectionClass.ToOriginal();
    LogModel(modelCollectionClass.Tests.First(), UnitSystemStatus.Original);
}

void LogModel(IModel model, UnitSystemStatus unitSystemStatus)
{
    Console.WriteLine($"----- {unitSystemStatus} --------");
    Console.WriteLine($"Distance: {model.Distance}");
        Console.WriteLine($"Temperature: {model.Temperature}");
        Console.WriteLine($"Distances: {string.Join(", ", model.Distances)}");
    Console.WriteLine("-------------------------------");
}


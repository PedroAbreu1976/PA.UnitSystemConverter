using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Demo.Model;
using PA.UnitSystemConverter.Demo.Model.Classes;

ConversionRegistry.RegisterConversion(new DummyConversion());

var houseCount = GetHouseCountFromUser();
while (houseCount != 0)
{
    var conversionOption = GetConversionOptionFromUser();

    string text = GetRecordClassOptionFromUser() switch
    {
        RecordClassOption.Record => PA.UnitSystemConverter.Demo.Model.Records.Demo.Run(houseCount, conversionOption),
        RecordClassOption.Class => PA.UnitSystemConverter.Demo.Model.Classes.Demo.Run(houseCount, conversionOption),
        _ => throw new ArgumentOutOfRangeException()
    };
    Console.WriteLine(text);
    houseCount = GetHouseCountFromUser();
}


int GetHouseCountFromUser()
{
    Console.WriteLine("How many houses do you want to create?");
    if (!int.TryParse(Console.ReadLine(), out int houseCount))
    {
        Console.WriteLine("Invalid input. Using default value of 1.");
        houseCount = 1;
    }
    return houseCount;
}

ConversionOption GetConversionOptionFromUser()
{
    Console.WriteLine("Choose an option for unit system conversion:");
    Console.WriteLine("1. Convert to Imperial than to Original");
    Console.WriteLine("2. Convert to Metric than To Original");
    Console.WriteLine("3. Convert to Imperial than to Metric");
    Console.WriteLine("4. Convert to Metric than to Imperial");
    if (!int.TryParse(Console.ReadLine(), out int conversionOption) || conversionOption < 1 || conversionOption > 4)
    {
        Console.WriteLine("Invalid input. Using default value of 1.");
        conversionOption = 1;
    }
    return (ConversionOption)conversionOption;
}

RecordClassOption GetRecordClassOptionFromUser()
{
    Console.WriteLine("Choose an option for record or class:");
    Console.WriteLine("1. Use Records");
    Console.WriteLine("2. Use Classes");
    if (!int.TryParse(Console.ReadLine(), out int recordClassOption) || recordClassOption < 1 || recordClassOption > 2)
    {
        Console.WriteLine("Invalid input. Using default value of 1.");
        recordClassOption = 1;
    }
    return (RecordClassOption)recordClassOption;
}

enum ConversionOption
{
    ImperialToOriginal = 1,
    MetricToOriginal = 2,
    ImperialToMetric = 3,
    MetricToImperial = 4
}

enum RecordClassOption
{
    Record = 1,
    Class = 2
}
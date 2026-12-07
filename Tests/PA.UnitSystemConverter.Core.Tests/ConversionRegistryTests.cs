using PA.UnitSystemConverter.Core;

namespace PA.UnitSystemConverter.Core.Tests;

public class ConversionRegistryTests
{
    [Fact]
    public void GetConversion_ReturnsRegisteredBuiltInConversion()
    {
        var conversion = ConversionRegistry.GetConversion<MeterToFeetConversion>();

        Assert.Equal(3.280839895013123, conversion.Factor);
        Assert.Equal("Meter", conversion.MetricUnit);
        Assert.Equal("Foot", conversion.ImperialUnit);
        Assert.Equal("m", conversion.MetricUnitSymbol);
        Assert.Equal("ft", conversion.ImperialUnitSymbol);
    }

    [Fact]
    public void RegisterConversion_MakesConversionAvailableAndRejectsDuplicateType()
    {
        var conversion = new Conversion(2.0, 1.0, "Test metric", "Test imperial", "tm", "ti");

        ConversionRegistry.RegisterConversion(conversion);

        Assert.Same(conversion, ConversionRegistry.GetConversion<Conversion>());
        Assert.Equal(2.0, ConversionRegistry.GetConversion<Conversion>().Factor);
        Assert.Throws<ArgumentException>(() => ConversionRegistry.RegisterConversion(conversion));
    }

    [Fact]
    public void GetConversion_WhenTypeIsNotRegistered_ThrowsInvalidOperationException()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => ConversionRegistry.GetConversion<IConversion>());

        Assert.Equal("No conversion registered for type IConversion", exception.Message);
    }
}

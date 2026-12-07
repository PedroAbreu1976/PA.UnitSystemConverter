namespace PA.UnitSystemConverter.Core;

/// <summary>Defines conversion metadata for a metric-to-imperial unit pair.</summary>
/// <param name="factor">The factor that multiplies a metric value.</param>
/// <param name="offset">The offset added after multiplying by the factor.</param>
/// <param name="metricUnit">The metric unit's display name.</param>
/// <param name="imperialUnit">The imperial unit's display name.</param>
/// <param name="metricUnitSymbol">The metric unit's symbol.</param>
/// <param name="imperialUnitSymbol">The imperial unit's symbol.</param>
public class Conversion(
    double factor,
    double offset,
    string metricUnit,
    string imperialUnit,
    string metricUnitSymbol,
    string imperialUnitSymbol)
    : IConversion
{
    /// <inheritdoc />
    public double Factor { get; } = factor;
    /// <inheritdoc />
    public double Offset { get; } = offset;
    /// <inheritdoc />
    public string MetricUnit { get; } = metricUnit;
    /// <inheritdoc />
    public string ImperialUnit { get; } = imperialUnit;
    /// <inheritdoc />
    public string MetricUnitSymbol { get; } = metricUnitSymbol;
    /// <inheritdoc />
    public string ImperialUnitSymbol { get; } = imperialUnitSymbol;
}

/// <summary>Converts meters to feet.</summary>
public sealed class MeterToFeetConversion() : Conversion(3.280839895013123, 0.0, "Meter", "Foot", "m", "ft");
/// <summary>Converts square meters to square feet.</summary>
public sealed class SquareMeterToSquareFootConversion() : Conversion(10.763910416709722, 0.0, "Square Meter", "Square Foot", "m²", "ft²");

/// <summary>Converts kilometers to miles.</summary>
public sealed class KilometerToMileConversion() : Conversion(1.0 / 1.609344, 0.0, "Kilometer", "Mile", "km", "mi");

/// <summary>Converts centimeters to inches.</summary>
public sealed class CentimeterToInchConversion() : Conversion(1.0 / 2.54, 0.0, "Centimeter", "Inch", "cm", "in");

/// <summary>Converts millimeters to inches.</summary>
public sealed class MillimeterToInchConversion() : Conversion(1.0 / 25.4, 0.0, "Millimeter", "Inch", "mm", "in");

/// <summary>Converts kilograms to pounds.</summary>
public sealed class KilogramToPoundConversion() : Conversion(1.0 / 0.45359237, 0.0, "Kilogram", "Pound", "kg", "lb");

/// <summary>Converts grams to ounces.</summary>
public sealed class GramToOunceConversion() : Conversion(1.0 / 28.349523125, 0.0, "Gram", "Ounce", "g", "oz");

/// <summary>Converts liters to US gallons.</summary>
public sealed class LiterToUsGallonConversion() : Conversion(1.0 / 3.785411784, 0.0, "Liter", "US Gallon", "L", "US gal");

/// <summary>Converts milliliters to US fluid ounces.</summary>
public sealed class MilliliterToUsFluidOunceConversion() : Conversion(1.0 / 29.5735295625, 0.0, "Milliliter", "US Fluid Ounce", "mL", "US fl oz");

/// <summary>Converts cubic meters to cubic feet.</summary>
public sealed class CubicMeterToCubicFootConversion() : Conversion(1.0 / (0.3048 * 0.3048 * 0.3048), 0.0, "Cubic Meter", "Cubic Foot", "m³", "ft³");

/// <summary>Converts kilometers per hour to miles per hour.</summary>
public sealed class KilometerPerHourToMilePerHourConversion() : Conversion(1.0 / 1.609344, 0.0, "Kilometer per Hour", "Mile per Hour", "km/h", "mph");

/// <summary>Converts meters per second to feet per second.</summary>
public sealed class MeterPerSecondToFootPerSecondConversion() : Conversion(1.0 / 0.3048, 0.0, "Meter per Second", "Foot per Second", "m/s", "ft/s");

/// <summary>Converts kilopascals to bar.</summary>
public sealed class KilopascalToBarConversion() : Conversion(1.0 / 100.0, 0.0, "Kilopascal", "Bar", "kPa", "bar");

/// <summary>Converts kilopascals to pounds per square inch.</summary>
public sealed class KilopascalToPsiConversion() : Conversion(1000.0 / (4.4482216152605 / 0.00064516), 0.0, "Kilopascal", "Pound per Square Inch", "kPa", "psi");

/// <summary>Converts kilopascals to millimeters of mercury.</summary>
public sealed class KilopascalToMillimeterOfMercuryConversion() : Conversion(1.0 / 0.133322387415, 0.0, "Kilopascal", "Millimeter of Mercury", "kPa", "mmHg");

/// <summary>Converts joules to calories.</summary>
public sealed class JouleToCalorieConversion() : Conversion(1.0 / 4.184, 0.0, "Joule", "Calorie", "J", "cal");

/// <summary>Converts kilowatt-hours to megajoules.</summary>
public sealed class KilowattHourToMegajouleConversion() : Conversion(3.6, 0.0, "Kilowatt-hour", "Megajoule", "kWh", "MJ");

/// <summary>Converts watts to horsepower.</summary>
public sealed class WattToHorsepowerConversion() : Conversion(1.0 / 745.6998715822702, 0.0, "Watt", "Horsepower", "W", "hp");

/// <summary>Converts degrees Celsius to degrees Fahrenheit.</summary>
public sealed class CelsiusToFahrenheitConversion() : Conversion(9.0 / 5.0, 32.0, "Degree Celsius", "Degree Fahrenheit", "°C", "°F");

/// <summary>Converts degrees Celsius to kelvins.</summary>
public sealed class CelsiusToKelvinConversion() : Conversion(1.0, 273.15, "Degree Celsius", "Kelvin", "°C", "K");

/// <summary>Converts degrees Fahrenheit to kelvins.</summary>
public sealed class FahrenheitToKelvinConversion() : Conversion(5.0 / 9.0, 273.15 - 32.0 * 5.0 / 9.0, "Degree Fahrenheit", "Kelvin", "°F", "K");

/// <summary>Converts degrees to radians.</summary>
public sealed class DegreeToRadianConversion() : Conversion(System.Math.PI / 180.0, 0.0, "Degree", "Radian", "°", "rad");
namespace PA.UnitSystemConverter.Core;

public class Conversion(
    double factor,
    double offset,
    string metricUnit,
    string imperialUnit,
    string metricUnitSymbol,
    string imperialUnitSymbol)
    : IConversion
{
    public double Factor { get; } = factor;
    public double Offset { get; } = offset;
    public string MetricUnit { get; } = metricUnit;
    public string ImperialUnit { get; } = imperialUnit;
    public string MetricUnitSymbol { get; } = metricUnitSymbol;
    public string ImperialUnitSymbol { get; } = imperialUnitSymbol;

}

public sealed class MeterToFeetConversion() : Conversion(3.280839895013123, 0.0, "Meter", "Foot", "m", "ft");
public sealed class SquareMeterToSquareFootConversion() : Conversion(10.763910416709722, 0.0, "Square Meter", "Square Foot", "m²", "ft²");

public sealed class KilometerToMileConversion() : Conversion(1.0 / 1.609344, 0.0, "Kilometer", "Mile", "km", "mi");

public sealed class CentimeterToInchConversion() : Conversion(1.0 / 2.54, 0.0, "Centimeter", "Inch", "cm", "in");

public sealed class MillimeterToInchConversion() : Conversion(1.0 / 25.4, 0.0, "Millimeter", "Inch", "mm", "in");

public sealed class KilogramToPoundConversion() : Conversion(1.0 / 0.45359237, 0.0, "Kilogram", "Pound", "kg", "lb");

public sealed class GramToOunceConversion() : Conversion(1.0 / 28.349523125, 0.0, "Gram", "Ounce", "g", "oz");

public sealed class LiterToUsGallonConversion() : Conversion(1.0 / 3.785411784, 0.0, "Liter", "US Gallon", "L", "US gal");

public sealed class MilliliterToUsFluidOunceConversion() : Conversion(1.0 / 29.5735295625, 0.0, "Milliliter", "US Fluid Ounce", "mL", "US fl oz");

public sealed class CubicMeterToCubicFootConversion() : Conversion(1.0 / (0.3048 * 0.3048 * 0.3048), 0.0, "Cubic Meter", "Cubic Foot", "m³", "ft³");

public sealed class KilometerPerHourToMilePerHourConversion() : Conversion(1.0 / 1.609344, 0.0, "Kilometer per Hour", "Mile per Hour", "km/h", "mph");

public sealed class MeterPerSecondToFootPerSecondConversion() : Conversion(1.0 / 0.3048, 0.0, "Meter per Second", "Foot per Second", "m/s", "ft/s");

public sealed class KilopascalToBarConversion() : Conversion(1.0 / 100.0, 0.0, "Kilopascal", "Bar", "kPa", "bar");

public sealed class KilopascalToPsiConversion() : Conversion(1000.0 / (4.4482216152605 / 0.00064516), 0.0, "Kilopascal", "Pound per Square Inch", "kPa", "psi");

public sealed class KilopascalToMillimeterOfMercuryConversion() : Conversion(1.0 / 0.133322387415, 0.0, "Kilopascal", "Millimeter of Mercury", "kPa", "mmHg");

public sealed class JouleToCalorieConversion() : Conversion(1.0 / 4.184, 0.0, "Joule", "Calorie", "J", "cal");

public sealed class KilowattHourToMegajouleConversion() : Conversion(3.6, 0.0, "Kilowatt-hour", "Megajoule", "kWh", "MJ");

public sealed class WattToHorsepowerConversion() : Conversion(1.0 / 745.6998715822702, 0.0, "Watt", "Horsepower", "W", "hp");

public sealed class CelsiusToFahrenheitConversion() : Conversion(9.0 / 5.0, 32.0, "Degree Celsius", "Degree Fahrenheit", "°C", "°F");

public sealed class CelsiusToKelvinConversion() : Conversion(1.0, 273.15, "Degree Celsius", "Kelvin", "°C", "K");

public sealed class FahrenheitToKelvinConversion() : Conversion(5.0 / 9.0, 273.15 - 32.0 * 5.0 / 9.0, "Degree Fahrenheit", "Kelvin", "°F", "K");

public sealed class DegreeToRadianConversion() : Conversion(System.Math.PI / 180.0, 0.0, "Degree", "Radian", "°", "rad");
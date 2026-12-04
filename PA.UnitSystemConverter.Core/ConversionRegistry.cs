using System;
using System.Collections.Generic;

namespace PA.UnitSystemConverter.Core;

public class ConversionRegistry
{
    private static readonly Dictionary<Type, IConversion> _conversions = new()
    {
        [typeof(MeterToFeetConversion)] = new MeterToFeetConversion(),
        [typeof(KilometerToMileConversion)] = new KilometerToMileConversion(),
        [typeof(CentimeterToInchConversion)] = new CentimeterToInchConversion(),
        [typeof(MillimeterToInchConversion)] = new MillimeterToInchConversion(),
        [typeof(KilogramToPoundConversion)] = new KilogramToPoundConversion(),
        [typeof(GramToOunceConversion)] = new GramToOunceConversion(),
        [typeof(LiterToUsGallonConversion)] = new LiterToUsGallonConversion(),
        [typeof(MilliliterToUsFluidOunceConversion)] = new MilliliterToUsFluidOunceConversion(),
        [typeof(CubicMeterToCubicFootConversion)] = new CubicMeterToCubicFootConversion(),
        [typeof(KilometerPerHourToMilePerHourConversion)] = new KilometerPerHourToMilePerHourConversion(),
        [typeof(MeterPerSecondToFootPerSecondConversion)] = new MeterPerSecondToFootPerSecondConversion(),
        [typeof(KilopascalToBarConversion)] = new KilopascalToBarConversion(),
        [typeof(KilopascalToPsiConversion)] = new KilopascalToPsiConversion(),
        [typeof(KilopascalToMillimeterOfMercuryConversion)] = new KilopascalToMillimeterOfMercuryConversion(),
        [typeof(JouleToCalorieConversion)] = new JouleToCalorieConversion(),
        [typeof(KilowattHourToMegajouleConversion)] = new KilowattHourToMegajouleConversion(),
        [typeof(WattToHorsepowerConversion)] = new WattToHorsepowerConversion(),
        [typeof(CelsiusToFahrenheitConversion)] = new CelsiusToFahrenheitConversion(),
        [typeof(CelsiusToKelvinConversion)] = new CelsiusToKelvinConversion(),
        [typeof(FahrenheitToKelvinConversion)] = new FahrenheitToKelvinConversion(),
        [typeof(DegreeToRadianConversion)] = new DegreeToRadianConversion(),
        [typeof(SquareMeterToSquareFootConversion)] = new SquareMeterToSquareFootConversion(),
    };

    public static void RegisterConversion<T>(T conversion) where T : IConversion
    {
        _conversions.Add(typeof(T), conversion);
    }

    public static T GetConversion<T>() where T : IConversion
    {
        if (_conversions.TryGetValue(typeof(T), out var conversion))
        {
            return (T)conversion;
        }
        throw new InvalidOperationException($"No conversion registered for type {typeof(T).Name}");
    }
}
using System;
using System.Collections.Generic;

namespace PA.UnitSystemConverter.Core;

/// <summary>
/// Registers and retrieves unit conversion implementations by their concrete type.
/// </summary>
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

    /// <summary>
    /// Registers a conversion instance under its concrete type.
    /// </summary>
    /// <typeparam name="T">The conversion implementation type.</typeparam>
    /// <param name="conversion">The conversion instance to register.</param>
    /// <exception cref="ArgumentException">A conversion of type <typeparamref name="T"/> is already registered.</exception>
    public static void RegisterConversion<T>(T conversion) where T : IConversion
    {
        _conversions.Add(typeof(T), conversion);
    }

    /// <summary>
    /// Gets the registered conversion instance of the specified type.
    /// </summary>
    /// <typeparam name="T">The conversion implementation type to retrieve.</typeparam>
    /// <returns>The registered conversion instance.</returns>
    /// <exception cref="InvalidOperationException">No conversion of type <typeparamref name="T"/> is registered.</exception>
    public static T GetConversion<T>() where T : IConversion
    {
        if (_conversions.TryGetValue(typeof(T), out var conversion))
        {
            return (T)conversion;
        }
        throw new InvalidOperationException($"No conversion registered for type {typeof(T).Name}");
    }
}
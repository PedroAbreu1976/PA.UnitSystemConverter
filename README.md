# PA.UnitSystemConverter

**PA.UnitSystemConverter** is a .NET source-generator package for converting model values between metric and imperial units. Annotate partial classes or records with the units they use, and the generator adds conversion methods and unit metadata accessors at compile time.

The generated API supports converting a model to metric, imperial, or its annotated original units; nullable numeric values; nested convertible models; and collections. Class conversions update the instance, while record conversions return updated copies. No runtime reflection is needed.

![NuGet Version](https://img.shields.io/nuget/v/PA.UnitSystemConverter)

## Features

- Generate `ToMetric()`, `ToImperial()`, and `ToOriginal()` for annotated classes and records.
- Associate individual values and value collections with built-in or custom conversions.
- Track the current unit system and retrieve each property's unit name and symbol.
- Convert nested models and collections, with optional custom type and collection casters.
- Use conversion extension methods directly for standalone numeric values.

## Install

Install the `PA.UnitSystemConverter` NuGet package in your application project. It includes the source generator and the `PA.UnitSystemConverter.Core` API required by generated code.

```sh
dotnet add package PA.UnitSystemConverter
```

The package targets .NET Standard 2.1. Use it from a compatible .NET target and a C# version that supports generic attributes (C# 11 or later). Ensure your annotated types are `partial` so the generator can add their conversion members.

### Copilot skill

On the first non-design-time build, the package copies its Copilot skill and templates to `.github/skills/unit-system-converter` under the nearest Git repository root above or containing the consuming project. Detection supports ordinary repositories (`.git/HEAD`) and worktrees or submodules (`.git` files), without requiring the Git executable. If no repository is found, the package uses the consuming project's directory. Supported versions of Visual Studio and VS Code can discover the skill when its root is the open workspace root. Restore alone does not install it. Start a new Copilot chat after the build; the agent chooses whether to use the skill based on the request.

To override automatic detection, set `PAUnitConverterSkillRoot` to the desired workspace root. For example, in a `Directory.Build.props` at that root:

```xml
<Project>
  <PropertyGroup>
    <PAUnitConverterSkillRoot>$(MSBuildThisFileDirectory)</PAUnitConverterSkillRoot>
  </PropertyGroup>
</Project>
```

Existing project-level copies are not moved or deleted when root detection selects a different destination. Remove obsolete copies after preserving any local changes.

The target does not overwrite an existing skill directory, including on package upgrades. To install an updated version, remove the old directory after preserving any local changes and rebuild. Set `PAUnitConverterInstallSkill` to `false` in the consuming project or `Directory.Build.props` to opt out. Installation requires the package's build assets and write access to the chosen directory.

## Quick start: class

Add unit annotations to a partial class. The default unit system is metric; each value's conversion type defines its metric/imperial pair.

```csharp
using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

[Convertible]
public partial class Person
{
    [ConvertibleValue<MeterToFeetConversion>]
    public double Height { get; set; }

    [ConvertibleValue<KilogramToPoundConversion>]
    public double Weight { get; set; }
}
```

Use the methods and unit metadata generated for `Person`:

```csharp
var person = new Person { Height = 1.8, Weight = 75 };

person.ToImperial(); // Updates this class instance.
Console.WriteLine($"{person.Height:F2} {person.GetHeightUnits().Symbol}"); // 5.91 ft

person.ToMetric();   // Converts the same instance back to metric.
person.ToOriginal(); // Restores the units declared as the original/default units.
```

`GetUnitSystemStatus()` reports the model's current unit-system status. Each annotated value also has a generated `Get<PropertyName>Units()` accessor returning a `UnitInfo` with `Name`, `Symbol`, and `UnitSystem` properties.

## Records

Records use the same annotations and generated methods. Their conversion methods return a converted copy rather than modifying the original record.

```csharp
using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

[Convertible]
public partial record Distance(
    [ConvertibleValue<KilometerToMileConversion>] double Value);

var metric = new Distance(10);
var imperial = metric.ToImperial();

Console.WriteLine(metric.Value);                      // 10
Console.WriteLine($"{imperial.Value:F2} {imperial.GetValueUnits().Symbol}"); // 6.21 mi
```

## Supported annotations

- `[Convertible]` marks a class or record for generation. It can take a default `UnitSystem`.
- `[ConvertibleValue<TConversion>]` marks a numeric property or parameter with its conversion.
- `[ConvertibleValueCollection<TConversion>]` marks a collection of numeric values for conversion.
- `[ConvertibleProperty]` marks a nested convertible model.
- `[ConvertibleCollection]` marks a collection of convertible models.
- `[TypeCaster<TCaster>]` and `[CollectionTypeCaster<TCaster>]` adapt interface-typed properties or the collection shape when needed.

A value or collection annotation may also specify its default unit system, for example `[ConvertibleValue<CelsiusToFahrenheitConversion>(UnitSystem.Imperial)]`.

### Start with Imperial units

Set a property's unit system to `UnitSystem.Imperial` when its initial value is already Imperial. You can set this on the individual value annotation, or set a default for the whole model with `[Convertible(UnitSystem.Imperial)]`. A model-level default makes every annotated value Imperial unless that property's value annotation explicitly sets `UnitSystem.Metric` (or another unit system). `ToMetric()` converts the values to metric, and `ToOriginal()` restores their annotated starting units:

```csharp
using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

[Convertible(UnitSystem.Imperial)]
public partial class Weather
{
    // Inherits the model's Imperial default.
    [ConvertibleValue<CelsiusToFahrenheitConversion>]
    public double Temperature { get; set; }

    // This property's explicit setting overrides the model default.
    [ConvertibleValue<MeterToFeetConversion>(UnitSystem.Metric)]
    public double Elevation { get; set; }
}

var weather = new Weather { Temperature = 68, Elevation = 100 };
weather.ToMetric();   // Temperature becomes 20 degrees Celsius; Elevation stays 100 m.
weather.ToOriginal(); // Temperature returns to 68 degrees Fahrenheit; Elevation stays 100 m.
```

### Convert a collection of values

Use `[ConvertibleValueCollection<TConversion>]` to convert each numeric item. Add a collection caster when the property needs a specific collection type, such as an array:

```csharp
using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

[Convertible]
public partial class Trip
{
    [ConvertibleValueCollection<KilometerToMileConversion>]
    [CollectionTypeCaster<ArrayCaster<double?>>]
    public double?[]? Distances { get; set; }
}

var trip = new Trip { Distances = new double?[] { 10.0, null, 25.0 } };
trip.ToImperial(); // Distances is now approximately [6.21, null, 15.53].
```

The conversion preserves null items. Without a collection caster, the generated value collection uses an enumerable result; use a caster such as `ListCaster<TItem>` or `EnumerableCaster<TItem>` when that better matches the property type.

## Extending conversions

### Add a custom unit pair

Implement `IConversion`, or derive from `Conversion`, to provide the conversion factor, offset, and unit labels. The conversion formula is:

```text
imperialValue = metricValue * Factor + Offset
metricValue   = (imperialValue - Offset) / Factor
```

For example, define kilometers to nautical miles and register it before converting an annotated model:

```csharp
using PA.UnitSystemConverter.Core;

public sealed class KilometerToNauticalMileConversion : Conversion
{
    public KilometerToNauticalMileConversion()
        : base(1.0 / 1.852, 0.0,
            "Kilometer", "Nautical Mile", "km", "nmi")
    {
    }
}

ConversionRegistry.RegisterConversion(new KilometerToNauticalMileConversion());

[Convertible]
public partial class Voyage
{
    [ConvertibleValue<KilometerToNauticalMileConversion>]
    public double Distance { get; set; }
}
```

The conversion type must have a public parameterless constructor because the attribute refers to it by type. Register custom conversions once during application startup, before using generated conversion methods. The package also provides conversions for common length, area, mass, volume, speed, pressure, energy, power, temperature, and angle units.

### Convert a number directly

The numeric extension methods can be used without annotating a model. These methods take an `IConversion` instance directly, so a custom conversion does not need to be registered for this use:

```csharp
using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

var conversion = new KilometerToMileConversion();
double miles = 10.0.ToImperial(conversion);
```

### Adapt an interface-typed nested model

When a nested property is exposed as an interface, provide a caster that maps it to the concrete generated type and back. The caster type must have a public parameterless constructor.

```csharp
public class PersonCaster : ITypeCaster<IPerson?, Person?>
{
    public Person? Cast(IPerson? source) => source as Person;
    public IPerson? CastBack(Person? target) => target;
}

[Convertible]
public partial class Room
{
    [ConvertibleProperty]
    [TypeCaster<PersonCaster>]
    public IPerson? Occupant { get; set; }
}
```

For collection properties, choose a built-in collection caster such as `ArrayCaster<TItem>`, `ListCaster<TItem>`, or `EnumerableCaster<TItem>`, or implement `ICollectionCaster<TCollection, TItem>` to produce your own collection shape. For example, annotate a numeric array with `[ConvertibleValueCollection<KilometerToMileConversion>]` and `[CollectionTypeCaster<ArrayCaster<double?>>]`.

### Convert a list of interface-typed models

Combine `[ConvertibleCollection]`, `[TypeCaster<TCaster>]`, and `[CollectionTypeCaster<TCaster>]` when a collection is declared as an interface list but its items are concrete generated models. The type caster converts each interface item to the concrete type for conversion and back; the collection caster returns the result in the requested collection shape (`List<IPerson?>` here).

```csharp
using PA.UnitSystemConverter.Core;
using PA.UnitSystemConverter.Core.Extensions;

public interface IPerson
{
    double Height { get; }
}

[Convertible]
public partial class Person : IPerson
{
    [ConvertibleValue<MeterToFeetConversion>]
    public double Height { get; set; }
}

public class PersonCaster : ITypeCaster<IPerson?, Person?>
{
    public Person? Cast(IPerson? source) => source as Person;
    public IPerson? CastBack(Person? target) => target;
}

[Convertible]
public partial class Group
{
    [ConvertibleCollection]
    [TypeCaster<PersonCaster>]
    [CollectionTypeCaster<ListCaster<IPerson>>]
    public List<IPerson?>? People { get; set; }
}

var group = new Group { People = [new Person { Height = 1.8 }] };
group.ToImperial();
// People remains List<IPerson?>; its Person item's height is now in feet.
```

## Namespaces

- Attributes, conversion types, `UnitSystem`, and the registry: `PA.UnitSystemConverter.Core`
- Numeric and model conversion extensions: `PA.UnitSystemConverter.Core.Extensions`

## Examples and source

See the repository's `PA.UnitSystemConverter.Demo` and `PA.UnitSystemConverter.Demo.Nuget` projects for runnable class and record samples, including nested objects, collections, and custom casters.

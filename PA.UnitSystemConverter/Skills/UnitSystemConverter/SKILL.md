---
name: unit-system-converter
description: Help agents integrate and use the PA.UnitSystemConverter .NET source-generator library to annotate models, convert metric and imperial values, and extend conversions or casters.
---

# PA.UnitSystemConverter

Use this skill when adding or changing application code that uses the `PA.UnitSystemConverter` NuGet package. The package generates conversion methods at compile time from attributes on partial model types; it does not rely on runtime reflection.

## Setup

1. Install `PA.UnitSystemConverter` in the consuming application project. The package includes the generator and `PA.UnitSystemConverter.Core` API.
2. Use a compatible target framework and C# 11 or later (generic attributes are required).
3. Import `PA.UnitSystemConverter.Core`; also import `PA.UnitSystemConverter.Core.Extensions` when using numeric conversion extensions.
4. Mark annotated classes and records `partial` so generated members can be added.

```sh
dotnet add package PA.UnitSystemConverter
```

## Annotate and convert models

`[Convertible]` enables generation. The default unit system is Metric. Associate each numeric property or parameter with its metric/imperial conversion type using `[ConvertibleValue<TConversion>]`.

See `templates/ConvertibleClass.cs.template` for a scalar model example and `templates/ConversionUsage.cs.template` for generated conversion methods and accessors. Classes are converted in place; `ToOriginal()` restores the annotated starting units.

Records use the same annotations, but their `ToMetric()`, `ToImperial()`, and `ToOriginal()` methods return converted copies. Keep and use the returned value; the source record is unchanged.

See `templates/ConvertibleRecord.cs.template` for a record model and `templates/ConversionUsage.cs.template` for copy-returning conversion calls. Retain the returned record; the source remains unchanged.

Generated unit accessors follow `Get<PropertyName>Units()` (for example, `GetHeightUnits()`). Use the generated unit metadata instead of hard-coding the displayed unit name or symbol.

## Choose the appropriate annotation

- `[ConvertibleValue<TConversion>]`: a scalar numeric property, field, or record parameter.
- `[ConvertibleValueCollection<TConversion>]`: a collection of numeric values; nullable items remain nullable.
- `[ConvertibleProperty]`: a nested convertible model.
- `[ConvertibleCollection]`: a collection of convertible models.
- `[TypeCaster<TCaster>]`: adapt between an interface/exposed type and the concrete generated type.
- `[CollectionTypeCaster<TCaster>]`: adapt the collection result to the property’s collection shape, such as an array or list.

A value/collection annotation can specify its own starting system. Set the model default with `[Convertible(UnitSystem.Imperial)]`; a value’s explicit setting overrides that model default. `ToOriginal()` restores each value to its annotated starting system, which can differ between properties.

See `templates/UnitSystemOverrides.cs.template` for a model-level default with a value-level starting system override.

For nullable or typed collections, select a caster that matches the property type. For example, a nullable numeric array can use `[CollectionTypeCaster<ArrayCaster<double?>>]`; built-in collection casters include `ArrayCaster<TItem>`, `ListCaster<TItem>`, and `EnumerableCaster<TItem>`. Without a collection caster, numeric collection conversion produces an enumerable result.

### Collection conversion behavior

Class collection conversion updates each class instance in place and returns the original sequence; a null class sequence remains null. Record collection conversion creates converted copies. Its `IEnumerable<T>` overload is deferred, so enumerate or materialize the result to perform conversion; array and `IList<T>` overloads materialize converted collections immediately. The generic record `IEnumerable<T>` overload returns an empty sequence for a null input, while array and `IList<T>` overloads preserve null. Choose the overload and collection caster deliberately when nullability or collection shape matters.

## Nested models and interface casters

A nested model must itself be convertible. If a property is exposed as an interface, use an `ITypeCaster<TSource, TTarget>` implementation to convert to the concrete generated model and back. Caster types must have a public parameterless constructor.

For a collection of interface-typed models, combine `[ConvertibleCollection]`, the item `[TypeCaster<TCaster>]`, and `[CollectionTypeCaster<TCaster>]` configured for the desired interface collection type. See `templates/NestedModelsAndCollections.cs.template` for nested and collection annotations and casters, or `PA.UnitSystemConverter.Demo/Model/Classes/House.cs`, `Room.cs`, and `PersonCaster.cs` for runnable examples.

## Custom conversions

Use a built-in conversion where it matches the units. To add a pair, implement `IConversion` or derive from `Conversion`, supplying `Factor`, `Offset`, and the metric/imperial unit names and symbols. The convention is:

```text
imperial = metric * Factor + Offset
metric   = (imperial - Offset) / Factor
```

A custom conversion referenced by an annotation must have a public parameterless constructor. Register it once during application startup, before calling generated conversion methods; see `templates/CustomConversion.cs.template` for an implementation and registration example.

`ConversionRegistry.RegisterConversion` uses the concrete type as the key; registering the same type more than once throws. Built-in conversions are already registered. For direct numeric conversion, instantiate or otherwise provide an `IConversion` and call `value.ToImperial(conversion)` or `value.ToMetric(conversion)`; this direct path does not require registry registration.

## Templates

Reusable C# templates are in `templates/`. Copy the relevant `.cs.template` file into the consuming project and replace the `{{...}}` tokens before compiling:

- `ConvertibleClass.cs.template` and `ConvertibleRecord.cs.template`: scalar and nullable-value models, following the demo's `Person` examples.
- `NestedModelsAndCollections.cs.template`: nested convertible types, interface casters, a model collection, and a nullable numeric array, following the demo's `House`, `Room`, and `Person` examples.
- `ImmutableListCaster.cs.template`: a custom `ICollectionCaster` that returns an `ImmutableList<TItem?>`, with example model annotations. Reference `System.Collections.Immutable` if it is not included by the target framework.
- `CustomConversion.cs.template`: a custom `IConversion` implementation. Add its commented registration line to application startup, once, before conversion.
- `ConversionUsage.cs.template`: generated accessors and conversion calls, including the class-mutating and record-copy behavior.
- `UnitSystemOverrides.cs.template`: a model-level default unit system with a value-level override.

The templates are starting points, not a package/project scaffold: ensure referenced interfaces and model types match the application, use the appropriate built-in conversion types for its units, and preserve nullable and collection shapes. The demo project `PA.UnitSystemConverter.Demo.Nuget` contains complete runnable counterparts.

## Troubleshooting checklist

If generated conversions or accessors are unavailable or fail at runtime, check that:

- The consuming project references `PA.UnitSystemConverter`, targets a compatible framework, and uses C# 11 or later.
- Every annotated class or record is `partial`, and the file imports `PA.UnitSystemConverter.Core`; conversion calls and numeric extensions also need `PA.UnitSystemConverter.Core.Extensions`.
- Each value or collection's annotated starting unit system matches the units of the input data; an explicit value setting overrides the model default.
- A custom conversion has a public parameterless constructor and is registered exactly once before generated conversion methods run. Do not manually register built-in conversions.
- Collection properties use a compatible collection caster when the generated result must preserve a specific shape or nullable item type; interface-typed nested models also need compatible type casters.

## Repository guidance and examples

When implementing a feature, preserve the distinction between mutating class conversions and copy-returning record conversions, keep model/property starting unit systems consistent with the input data, and verify generated code by building the consuming project.

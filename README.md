# Unit system converter

Conversion factors and offsets describe the forward conversion from metric to imperial:

```text
imperial = metric * Factor + Offset
metric = (imperial - Offset) / Factor
```

Custom `IConversion` implementations must follow this convention. This corrects the previous reversed behavior of `ToMetric` and `ToImperial`. For a custom conversion defined for the previous behavior, use `newFactor = 1 / oldFactor` and `newOffset = -oldOffset / oldFactor` to preserve its intended results.

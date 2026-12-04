using PA.UnitSystemConverter.Writers;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Creators;

internal static partial class ConvertibleClassCreator
{
    private static IEnumerable<FieldWriter> CreateFieldWriters(this ConvertibleClassInfo classInfo) =>
        [
            .. classInfo.CreateConverterFields(),
            .. classInfo.CreateTypeCasterFields(),
            .. classInfo.CreateCollectionTypeCasterFields(),
            classInfo.CreateUnitSystemStatusField(),
            .. classInfo.CreateUnitInfoFields()
        ];

    private static IEnumerable<FieldWriter> CreateConverterFields(this ConvertibleClassInfo classInfo) =>
        classInfo.Converters
            .Select(x => new FieldWriter
            {
                Name = $"{x.FieldName}",
                TypeName = x.TypeFullName,
                Value = $"ConversionRegistry.GetConversion<{x.TypeFullName}>()",
                IsReadonly = true,
                IsStatic = true
            });

    private static IEnumerable<FieldWriter> CreateTypeCasterFields(this ConvertibleClassInfo classInfo) =>
        classInfo.TypeCasters
            .Select(x => new FieldWriter
            {
                Name = $"{x.FieldName}",
                TypeName = x.TypeFullName,
                Value = $"new()",
                IsReadonly = true,
                IsStatic = true
            });

    private static IEnumerable<FieldWriter> CreateCollectionTypeCasterFields(this ConvertibleClassInfo classInfo) =>
        classInfo.CollectionTypeCasters
            .Select(x => new FieldWriter
            {
                Name = $"{x.FieldName}",
                TypeName = x.TypeFullName,
                Value = $"new()",
                IsReadonly = true,
                IsStatic = true
            });

    private static FieldWriter CreateUnitSystemStatusField(this ConvertibleClassInfo classInfo) =>
        new FieldWriter
        {
            Name = "_UnitSystemStatus",
            TypeName = TypeNameConstants.UnitSystemStatus,
            Value = "UnitSystemStatus.Original"
        };

    private static IEnumerable<FieldWriter> CreateUnitInfoFields(this ConvertibleClassInfo classInfo) =>
        classInfo.Properties
            .Where(x => x.HasConverter)
            .Select(x => new FieldWriter
            {
                Name = $"_{x.PropertyName}Units",
                TypeName = TypeNameConstants.UnitInfo,
                Value = $"(({TypeNameConstants.UnitSystem}){x.DefaultUnitSystem}).GetInfo({x.ConversionTypeInfo.FieldName})"
            });
}

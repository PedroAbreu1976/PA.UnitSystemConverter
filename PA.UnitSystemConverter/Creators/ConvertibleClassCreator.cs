using Microsoft.CodeAnalysis;
using PA.UnitSystemConverter.Extensions;
using PA.UnitSystemConverter.Models;
using PA.UnitSystemConverter.Writers;
using System.Collections.Generic;
using System.Linq;

namespace PA.UnitSystemConverter.Creators;

internal static partial class ConvertibleClassCreator
{
    internal static void CreateConvertibleClass(this SourceProductionContext context, ClassDef classDef)
    {
        var fileWriter = classDef.CreateFileWriter();
        context.AddSource($"{classDef.Name}.partial.convertible.g.cs", fileWriter.ToString());
    }

    private static FileWriter CreateFileWriter(this ClassDef classDef) =>
        new FileWriter
        {
            Namespace = classDef.Namespace,
            Usings = [TypeNameConstants.CoreNamespace, TypeNameConstants.CoreExtensionsNamespace],
            TypeWriters =
            [
                classDef.CreateClassWriter(),
            ]
        };

    private static ClassWriter CreateClassWriter(this ClassDef classDef)
    {
        var info = new ConvertibleClassInfo(classDef);

        var allFields = info.CreateFieldWriters();
        var methodWriters = info.CreateMethodWriters();
        var convertibleInterface = info.IsRecord
            ? $"{TypeNameConstants.ConvertibleRecordInterface}<{classDef.Name}>"
            : $"{TypeNameConstants.ConvertibleClassInterface}<{classDef.Name}>";

        return new ClassWriter
        {
            Name = classDef.Name,
            IsRecord = classDef.IsRecord,
            IsPartial = true,
            Interfaces = [convertibleInterface],
            Comments = info.DefaultUnitSystem,
            MethodWriters = methodWriters,
            FieldWriters = allFields
        };
    }


    





}

using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Linq;
using PA.UnitSystemConverter.Extensions;

namespace PA.UnitSystemConverter.Writers
{
    internal class ClassWriter : TypeWriter
    {
        public ClassWriter()
        : base()
        {
        }

        public bool IsRecord { get; set; }

        public IEnumerable<string> Arguments { get; set; } = new List<string>();

        public IEnumerable<ClassMethodWriter> MethodWriters { get; set; } = new List<ClassMethodWriter>();

        public IEnumerable<PropertyWriter> PropertyWriters { get; set; } = new List<PropertyWriter>();

        public IEnumerable<FieldWriter> FieldWriters { get; set; } = new List<FieldWriter>();

        public bool IsStatic { get; set; }

        public bool IsPartial { get; set; }

        public string Comments { get; set; }

        public override string ToString()
        {
            var staticModifier = IsStatic ? "static " : "";
            var partialModifier = IsPartial ? "partial " : "";
            var argumentsList = Arguments.Any() ? $"({Arguments.Join(", ")})" : "";
            var interfaceList = Interfaces.Any() ? ": " + Interfaces.Join(", ") : "";
            var classType = IsRecord ? "record" : "class";
            var comments = string.IsNullOrEmpty(Comments) ? "" : $"/// {Comments}\n";
            return $@"
{comments}public {staticModifier}{partialModifier}{classType} {Name}{argumentsList}{interfaceList}
{{
    {FieldWriters.Select(x=>x.ToString()).Join("\n")}
    {PropertyWriters.Select(x => x.ToString()).Join("\n")}
    {MethodWriters.Select(x=>x.ToString()).Join("\n")}
}}";
        }
    }
}

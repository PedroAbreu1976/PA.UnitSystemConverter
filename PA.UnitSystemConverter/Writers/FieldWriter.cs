using System;
using System.Collections.Generic;
using System.Text;

namespace PA.UnitSystemConverter.Writers;

internal class FieldWriter
{
    public string Name { get; set; }
    public string TypeName { get; set; }
    public string Value { get; set; }
    public string Accessibility { get; set; } = "private";
    public bool IsStatic { get; set; } 
    public bool IsReadonly { get; set; }
    public string Comment { get; set; }

    public override string ToString()
    {
        var staticText = IsStatic ? "static " : "";
        var readonlyText = IsReadonly ? "readonly " : "";
        var valueText = string.IsNullOrWhiteSpace(Value) ? "" : $" = {Value}";
        var commentText = string.IsNullOrWhiteSpace(Comment) ? "" : $" // {Comment}\n";
        return $"{commentText}{Accessibility} {staticText}{readonlyText}{TypeName} {Name}{valueText};";
    }
}

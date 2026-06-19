using System.Text;

namespace FieldMapper;

public class OutputFormatter(FormatDefinition format)
{
    public string ToString(IEnumerable<Field> fields)
    {
        StringBuilder output = new();
        ToStringBuilder(output, fields, 0);
        return output.ToString();
    }

    private void ToStringBuilder(StringBuilder output, IEnumerable<Field> fields, int indent)
    {
        foreach (var field in fields)
        {
            output.AppendLine($"{new(' ', indent)}{format.Delimiter} {field.Value}");
            if (field.Children.Count > 0)
            {
                ToStringBuilder(output, field.Children, indent + format.Indent);
            }
        }
    }
}
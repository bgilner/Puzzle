namespace FieldMapper;

public record Field
{
    public string Value { get; set; } = string.Empty;
    public List<Field> Children { get; set; } = [];
}

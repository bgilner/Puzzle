namespace FieldMapper;

public static class FieldExtensions
{
    /// <summary>
    /// Orders the field list based on the provided orderings.
    /// Each dictionary key is the field name (or "root" for top-level fields)
    /// The dictionary value is a list of ordered child field names
    /// Example of orderings:
    ///     Dictionary<string, List<string>> orderings = new()
    ///     {
    ///         { "root", ["email", "externalId", "id", "name", "type"] },
    ///         { "type", ["customFields", "id", "name"]},
    ///         { "customFields", ["c1", "c2", "c3"]}
    ///     }
    /// If an ordering isn't specified the fields will remain in their existing order
    /// </summary>
    public static IEnumerable<Field> OrderBy(this List<Field> fields, Dictionary<string, List<string>> orderings, string field = "root")
        => fields.OrderBy(x =>
            {
                if (!orderings.TryGetValue(field, out var order))
                {
                    return int.MaxValue;
                }

                int index = order.IndexOf(x.Value);
                return index == -1 ? int.MaxValue : index;

            })
            .Select(x => new Field
            {
                Value = x.Value,
                Children = x.Children.Count > 0 ? [.. OrderBy(x.Children, orderings, x.Value)] : x.Children
            });
}

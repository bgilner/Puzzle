namespace FieldMapper;

public class Mapper(MapDefinition map)
{
    public List<Field> Parse(string input)
    {
        if (input.Length < 2 || input[0] != map.GroupSymbolStart || input[input.Length - 1] != map.GroupSymbolEnd)
        {
            Console.WriteLine($"ERROR: input must be enclosed in {map.GroupSymbolStart} and {map.GroupSymbolEnd}.");
            return [];
        }

        var parenthesis = 1;
        Stack<List<Field>> fields = [];
        List<Field> currentFields = [];
        Field currentField = new();

        for (int i = 1; i < input.Length; i++)
        {
            var c = input[i];
            var lastC = input[i - 1];
            if (c == ' ')
            {
                continue;
            }

            if (c == map.GroupSymbolStart)
            {
                if (lastC == map.GroupSymbolStart || lastC == map.GroupSymbolEnd)
                {
                    Console.WriteLine("ERROR: invalid grouping structure.");
                    return [];
                }
                currentFields.Add(currentField);
                fields.Push(currentFields);
                currentFields = currentField.Children;
                currentField = new();
                parenthesis++;
                continue;
            }

            if (c == map.FieldSeparator || c == map.GroupSymbolEnd)
            {
                if (lastC == map.GroupSymbolStart)
                {
                    Console.WriteLine("ERROR: invalid grouping structure. Empty group.");
                    return [];
                }
                if (currentField.Value != string.Empty)
                {
                    currentFields.Add(currentField);
                    currentField = new();
                }
                if (c == map.GroupSymbolEnd)
                {
                    parenthesis--;
                    if (fields.Count > 0)
                    {
                        currentFields = fields.Pop();
                    }
                }
                continue;

            }
            currentField.Value += c;
        }

        if (parenthesis != 0)
        {
            Console.WriteLine($"ERROR: unterminated grouping symbol '{map.GroupSymbolEnd}' is missing.");
            return [];
        }
        return currentFields;
    }
}

using FieldMapper;

if (args.Length != 1)
{
    Console.WriteLine("USAGE: FileMapper accepts the input string as a single argument. Example:");
    Console.WriteLine("FieldMapper \"(id, name, email, type(id, name, customFields(c1, c2, c3)), externalId)\"");
    return;
}

var input = args[0];
Mapper mapper = new(new('(', ')', ','));
OutputFormatter formatter = new(new('-', 2));

Console.WriteLine("Mapping input:");
Console.WriteLine(input);
Console.WriteLine();

Console.WriteLine("Output format 1:");
Console.WriteLine(formatter.ToString(mapper.Parse(input)));

Console.WriteLine("Output format 2:");
Dictionary<string, List<string>> orderings = new()
{
    ["root"] =          ["email", "externalId", "id", "name", "type"],
    ["type"] =          ["customFields", "id", "name"],
    ["customFields"] =  ["c1", "c2", "c3"]
};
Console.WriteLine(formatter.ToString(mapper.Parse(input).OrderBy(orderings)));

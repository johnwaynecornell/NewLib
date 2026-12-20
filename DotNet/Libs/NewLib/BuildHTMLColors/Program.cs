// See https://aka.ms/new-console-template for more information

using System.Text;
using AngleSharp.Html.Parser;
using AngleSharp.Dom;

Console.WriteLine("Hello, World!");

AngleSharp.Html.Parser.HtmlParser htmlParser = new HtmlParser();
string source = File.ReadAllText("Input.htm");

var doc = htmlParser.ParseDocument(source);

IElement? elem = doc.Body?.FirstElementChild?.FirstElementChild
    ?? throw new InvalidDataException("Expected a color group in the HTML body.");

StringBuilder groups = new StringBuilder();
StringBuilder table = new StringBuilder();

groups.AppendLine("public partial class HtmlColors");
groups.AppendLine("{");

groups.AppendLine("public static Dictionary<string, List<String>> ColorGroups;");
groups.AppendLine("public static List<String> Colors;");

groups.AppendLine("static HtmlColors()");
groups.AppendLine("{");
groups.AppendLine("\tColorGroups = new Dictionary<string,List<string>>();");
groups.AppendLine("\tColors = new List<string>>();");

while (elem != null)
{
    StringBuilder colors = new StringBuilder();
    
    string color = elem.TextContent.ToLower().Trim();
    color = color.Substring(0, color.IndexOf(' '));
    Console.WriteLine(color);

    bool F = true;
    groups.AppendLine($"\tColorGroups[\"{color}\"] = new List<string>{{");
    
    var groupTable = elem.NextElementSibling
        ?? throw new InvalidDataException($"Missing table for color group {color}.");
    var l = groupTable.FirstElementChild;

    if (l != null)
    {
        groups.Append("\t\t");

        for (var elem2 = l.FirstElementChild?.NextElementSibling; elem2 != null; elem2 = elem2.NextElementSibling)
        {
            var elem3 = elem2.FirstElementChild?.NextElementSibling
                ?? throw new InvalidDataException($"Missing color name in group {color}.");

            string color_name = elem3.TextContent.Trim();
            string hex = elem3.NextElementSibling?.TextContent.Trim()
                ?? throw new InvalidDataException($"Missing hex value for {color_name}.");

            if (!F) groups.Append(", ");
            F = false;

            groups.Append($"\"{color_name}\"");

            colors.AppendLine($"\tColors.Add(\"{color_name}\");");

            table.AppendLine(
                $"public static rgba_b {color_name} = new rgba_b(0x{hex.Substring(1, 2)}, 0x{hex.Substring(3, 2)}, 0x{hex.Substring(5, 2)});");
        }

        groups.AppendLine("};");
        groups.AppendLine(colors.ToString());
    }

    elem = groupTable.NextElementSibling;
}

groups.AppendLine("};");
groups.AppendLine(table.ToString());
groups.AppendLine("};");

Console.WriteLine(groups.ToString());
// MIT License
// Copyright (c) 2026 John W. Cornell
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NewLib;

/// <summary>Standalone, versioned authored palette document; Name is descriptive, not identity.</summary>
public sealed record PaletteDocument(string Name, PaletteDefinition Value);

public static class PaletteJson
{
    public const string Format = "NewLib.Palette";
    public const int Version = 1;

    public static string Capture(PaletteDefinition value, string name = "Palette")
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return JsonSerializer.Serialize(new { format = Format, version = Version, name, value }, Options());
    }

    public static bool TryParse(string json, out PaletteDocument? document, out string? error)
    {
        document = null;
        try
        {
            using var parsed = JsonDocument.Parse(json);
            var fields = PaletteDefinitionJsonConverter.Fields(parsed.RootElement, "format", "version", "name", "value");
            if (fields["format"].GetString() != Format) throw new JsonException("Expected " + Format + ".");
            if (fields["version"].GetInt32() != Version) throw new JsonException("Unsupported palette version.");
            var name = fields["name"].GetString();
            if (string.IsNullOrWhiteSpace(name)) throw new JsonException("Expected a nonempty palette name.");
            var value = fields["value"].Deserialize<PaletteDefinition>(Options()) ?? throw new JsonException("Missing palette.");
            document = new(name,value); error = null; return true;
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException or FormatException or OverflowException)
        { error = ex.Message; return false; }
    }

    private static JsonSerializerOptions Options() => new() { WriteIndented = true, Converters = { new PaletteDefinitionJsonConverter() } };
}

/// <summary>Explicit semantic codec for use in standalone documents or nested parameter values.
/// Does not serialize derived interpolation, presentation or treatment properties.</summary>
public sealed class PaletteDefinitionJsonConverter : JsonConverter<PaletteDefinition>
{
    public override bool HandleNull => true;

    public override PaletteDefinition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = Fields(document.RootElement,"domain","lowerBoundary","upperBoundary","stops");
        var domain = Fields(value["domain"],"minimum","maximum");
        var stops = new List<PaletteStop>();
        foreach (var element in value["stops"].EnumerateArray())
        {
            var stop = Fields(element,"position","color");
            double? position = stop["position"].ValueKind == JsonValueKind.Null ? null : stop["position"].GetDouble();
            var channels = stop["color"].EnumerateArray().Select(c=>c.GetDouble()).ToArray();
            if (channels.Length != 4) throw new JsonException("Expected four RGBA channels.");
            stops.Add(new(position,new(channels[0],channels[1],channels[2],channels[3])));
        }
        try
        {
            return new(stops,domain["minimum"].GetDouble(),domain["maximum"].GetDouble(),
                Boundary(value["lowerBoundary"]), Boundary(value["upperBoundary"]));
        }
        catch (ArgumentException ex) { throw new JsonException(ex.Message,ex); }
    }

    public override void Write(Utf8JsonWriter writer, PaletteDefinition value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(value);
        writer.WriteStartObject();
        writer.WritePropertyName("domain"); writer.WriteStartObject();
        writer.WriteNumber("minimum",value.DomainMinimum); writer.WriteNumber("maximum",value.DomainMaximum); writer.WriteEndObject();
        writer.WriteString("lowerBoundary",value.Lower.ToString()); writer.WriteString("upperBoundary",value.Upper.ToString());
        writer.WritePropertyName("stops"); writer.WriteStartArray();
        foreach (var stop in value.Stops)
        {
            writer.WriteStartObject();
            if (stop.Position is double position) writer.WriteNumber("position",position);
            else writer.WriteNull("position");
            writer.WritePropertyName("color"); writer.WriteStartArray();
            writer.WriteNumberValue(stop.Color.r);writer.WriteNumberValue(stop.Color.g);
            writer.WriteNumberValue(stop.Color.b);writer.WriteNumberValue(stop.Color.a);
            writer.WriteEndArray(); writer.WriteEndObject();
        }
        writer.WriteEndArray(); writer.WriteEndObject();
    }

    private static PaletteBoundary Boundary(JsonElement value) => value.GetString() switch
    {
        "Hold" => PaletteBoundary.Hold,
        "Transparent" => PaletteBoundary.Transparent,
        _ => throw new JsonException("Unknown palette boundary policy.")
    };

    internal static Dictionary<string,JsonElement> Fields(JsonElement value,params string[] names)
    {
        if (value.ValueKind!=JsonValueKind.Object) throw new JsonException("Expected JSON object.");
        var fields=new Dictionary<string,JsonElement>(StringComparer.Ordinal);
        foreach(var property in value.EnumerateObject())
        {
            if(!names.Contains(property.Name,StringComparer.Ordinal))throw new JsonException($"Unknown property '{property.Name}'.");
            if(!fields.TryAdd(property.Name,property.Value))throw new JsonException($"Duplicate property '{property.Name}'.");
        }
        foreach(var name in names)if(!fields.ContainsKey(name))throw new JsonException($"Missing property '{name}'.");
        return fields;
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;
using JWCEssentials.net.Binding;
using CrystalImageLab.Operations;
using NewLib;

namespace CrystalImageLab;

internal sealed record OperationPreset(string Name, ImageOperation Operation, ParameterRestoration Restoration);

internal static class OperationPresetJson
{
    internal const string Format = "CrystalImageLab.OperationPreset";
    internal const int Version = 1;
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = {new JsonStringEnumConverter(null,false),new PaletteDefinitionJsonConverter(),new RgbaConverter()}
    };

    // Never persist the document handle or claim Interpolate is a complete portable operation.
    internal static bool Supported(ImageOperation operation) => operation is not InterpolateOperation;

    internal static string Capture(ImageOperation operation)
    {
        if(!Supported(operation))throw new InvalidOperationException("This operation requires a live secondary image.");
        using var values=JsonDocument.Parse(ParameterJson.Capture(operation.Parameters,Options));
        return JsonSerializer.Serialize(new { format=Format,version=Version,name=operation.Name,
            operation=operation.Id,parameters=values.RootElement },Options);
    }

    internal static bool TryPrepare(string json,IEnumerable<ImageOperation> operations,out OperationPreset? preset,out string? error)
    {
        preset=null;
        try
        {
            using var parsed=JsonDocument.Parse(json);
            var root=parsed.RootElement;
            ParameterJson.RequireUniqueProperties(root);
            if(root.ValueKind!=JsonValueKind.Object)throw new JsonException("Expected an operation preset object.");
            string[] names=["format","version","name","operation","parameters"];
            foreach(var property in root.EnumerateObject())
                if(!names.Contains(property.Name,StringComparer.Ordinal))throw new JsonException($"Unknown property '{property.Name}'.");
            foreach(var name in names)
                if(!root.TryGetProperty(name,out _))throw new JsonException($"Missing property '{name}'.");
            if(root.GetProperty("format").GetString()!=Format)throw new JsonException("Expected "+Format+".");
            if(root.GetProperty("version").GetInt32()!=Version)throw new JsonException("Unsupported operation preset version.");
            var nameValue=root.GetProperty("name").GetString();
            if(string.IsNullOrWhiteSpace(nameValue))throw new JsonException("Expected a nonempty preset name.");
            var id=root.GetProperty("operation").GetString();
            var operation=operations.SingleOrDefault(o=>o.Id==id)
                ??throw new JsonException($"Unknown operation '{id}'.");
            if(!Supported(operation))throw new JsonException("This operation requires a live secondary image.");
            if(!ParameterJson.TryPrepare(root.GetProperty("parameters"),operation.Parameters,Options,out var restoration,out error))return false;
            if(operation is ResizeOperation r)
            {
                int w=(int)restoration!.Assignments.Single(a=>ReferenceEquals(a.Parameter,r.Width)).Value!;
                int h=(int)restoration.Assignments.Single(a=>ReferenceEquals(a.Parameter,r.Height)).Value!;
                if(ResizeOperation.ValidateSize(w,h) is {} invalid)throw new JsonException(invalid);
            }
            preset=new(nameValue,operation,restoration!);error=null;return true;
        }
        catch(Exception ex) when(ex is JsonException or ArgumentException or InvalidOperationException or FormatException or OverflowException)
        {error=ex.Message;return false;}
    }

    private sealed class RgbaConverter:JsonConverter<rgba_f>
    {
        public override rgba_f Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
        {
            using var doc=JsonDocument.ParseValue(ref reader);
            var channels=doc.RootElement.EnumerateArray().Select(e=>e.GetSingle()).ToArray();
            if(channels.Length!=4||channels.Any(c=>!float.IsFinite(c)))throw new JsonException("Expected four finite RGBA channels.");
            return new(channels[0],channels[1],channels[2],channels[3]);
        }
        public override void Write(Utf8JsonWriter writer,rgba_f value,JsonSerializerOptions options)
        {
            writer.WriteStartArray();writer.WriteNumberValue(value.r);writer.WriteNumberValue(value.g);
            writer.WriteNumberValue(value.b);writer.WriteNumberValue(value.a);writer.WriteEndArray();
        }
    }
}

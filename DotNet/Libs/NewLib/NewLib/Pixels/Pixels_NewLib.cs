using System;

namespace NewLib;

/// <summary>
/// Utility class for mapping and converting between NewLib pixel types, Eisel types, and PixData format strings.
/// </summary>
public class Pixels_NewLib
{
    /// <summary>
    /// List of standard pixel type names supported by NewLib.
    /// </summary>
    public static string[] pixNames = new[]{
        "abgr_b", "abgr_d", "abgr_f", "abgr_s",
        "argb_b", "argb_d", "argb_f", "argb_s",
        "bgr_b",  "bgr_d",  "bgr_f",  "bgr_s",
        "bgra_b", "bgra_d", "bgra_f", "bgra_s",
        "lum_b",  "lum_d",  "lum_f",  "lum_s",
        "rgb_b",  "rgb_d",  "rgb_f",  "rgb_s",
        "rgba_b", "rgba_d", "rgba_f", "rgba_s",
        "rgbla_b","rgbla_d","rgbla_f","rgbla_s",
    };
    
    /// <summary>
    /// Maps NewLib pixel types to their corresponding default Eisel implementation types.
    /// </summary>
    public static Dictionary<Type, Type> PixelTypeMap = new()
    {
        { typeof(rgba_b), typeof(BEisel) },
        { typeof(rgba_f), typeof(FEisel) },
        { typeof(rgba_s), typeof(SEisel) },
        { typeof(rgba_d), typeof(DEisel) },
    };
    
    /// <summary>
    /// Gets the .NET Type for a pixel type name.
    /// </summary>
    /// <param name="name">The name of the pixel type (e.g., "rgba_b").</param>
    /// <returns>The <see cref="Type"/> of the pixel struct.</returns>
    public static Type pixType(string name)
        => typeof(Pixels_NewLib).Assembly.GetType("NewLib." + name);

    /// <summary>
    /// Returns the PixData format string for a NewLib pixel type name.
    /// </summary>
    /// <example>
    /// "rgba_b" → "rgba:int8", "rgba_s" → "rgba:int16", "bgra_f" → "bgra:float32", "rgba_d" → "rgba:float64"
    /// </example>
    /// <param name="pixTypeName">The NewLib pixel type name.</param>
    /// <returns>A PixData format string.</returns>
    public static string pixFormatOf(string pixTypeName)
    {
        int under = pixTypeName.LastIndexOf('_');
        if (under < 0) return "";
        string channels = pixTypeName[..under];
        string type = pixTypeName[(under + 1)..] switch {
            "b" => "int8",
            "s" => "int16",
            "f" => "float32",
            "d" => "float64",
            _   => ""
        };
        return type.Length == 0 ? "" : $"{channels}:{type}";
    }
    
    /// <summary>
    /// Returns the PixData format string for a .NET Type.
    /// </summary>
    /// <param name="t">The type (typically a pixel struct).</param>
    /// <returns>A PixData format string.</returns>
    public static string pixFormatOf(Type t) => pixFormatOf(t.Name);

    /// <summary>
    /// Returns the NewLib pixel type name for a PixData format string.
    /// </summary>
    /// <example>
    /// "rgba:int8" → "rgba_b", "rgba:int16" → "rgba_s", "bgra:float32" → "bgra_f", "rgba:float64" → "rgba_d"
    /// </example>
    /// <param name="pixFormat">The PixData format string.</param>
    /// <returns>A NewLib pixel type name.</returns>
    public static string pixTypeNameFor(string pixFormat)
    {
        int colon = pixFormat.IndexOf(':');
        if (colon < 0) return "";
        string channels = pixFormat[..colon];
        string suffix = pixFormat[(colon + 1)..] switch {
            "int8"    => "b",
            "int16"   => "s",
            "float32" => "f",
            "float64" => "d",
            _         => ""
        };
        return suffix.Length == 0 ? "" : $"{channels}_{suffix}";
    }
}
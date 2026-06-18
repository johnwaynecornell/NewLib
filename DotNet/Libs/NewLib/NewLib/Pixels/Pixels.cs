using System;

namespace NewLib;

public class Pixels
{
    public static string[] pixNames = new[]{ "abgr_b", "abgr_d", "abgr_f", "argb_b", "argb_d", "argb_f", "bgr_b", "bgr_d", 
        "bgr_f", "bgra_b", "bgra_d", "bgra_f", "lum_b", "lum_d", "lum_f", "rgb_b", "rgb_d", "rgb_f", "rgba_b", 
        "rgba_d", "rgba_f", "rgbla_b", "rgbla_d", "rgbla_f" };

    public static Type pixType(string name)
    {
        return typeof(Pixels).Assembly.GetType("NewLib." + name);
    }
}
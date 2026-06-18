using System.Reflection;

namespace NewLib;

public partial class HtmlColors
{
	public static Dictionary<string, List<String>> ColorGroups;
	public static List<String> Colors;

	static HtmlColors()
	{
		ColorGroups = new Dictionary<string, List<string>>();
		Colors = new List<string>();
		ColorGroups["red"] = new List<string>
		{
			"IndianRed", "LightCoral", "Salmon", "DarkSalmon", "LightSalmon", "Crimson", "Red", "FireBrick", "DarkRed"
		};
		Colors.Add("IndianRed");
		Colors.Add("LightCoral");
		Colors.Add("Salmon");
		Colors.Add("DarkSalmon");
		Colors.Add("LightSalmon");
		Colors.Add("Crimson");
		Colors.Add("Red");
		Colors.Add("FireBrick");
		Colors.Add("DarkRed");

		ColorGroups["pink"] = new List<string>
		{
			"Pink", "LightPink", "HotPink", "DeepPink", "MediumVioletRed", "PaleVioletRed"
		};
		Colors.Add("Pink");
		Colors.Add("LightPink");
		Colors.Add("HotPink");
		Colors.Add("DeepPink");
		Colors.Add("MediumVioletRed");
		Colors.Add("PaleVioletRed");

		ColorGroups["orange"] = new List<string>
		{
			"LightSalmon", "Coral", "Tomato", "OrangeRed", "DarkOrange", "Orange"
		};
		Colors.Add("LightSalmon");
		Colors.Add("Coral");
		Colors.Add("Tomato");
		Colors.Add("OrangeRed");
		Colors.Add("DarkOrange");
		Colors.Add("Orange");

		ColorGroups["yellow"] = new List<string>
		{
			"Gold", "Yellow", "LightYellow", "LemonChiffon", "LightGoldenrodYellow", "PapayaWhip", "Moccasin",
			"PeachPuff", "PaleGoldenrod", "Khaki", "DarkKhaki"
		};
		Colors.Add("Gold");
		Colors.Add("Yellow");
		Colors.Add("LightYellow");
		Colors.Add("LemonChiffon");
		Colors.Add("LightGoldenrodYellow");
		Colors.Add("PapayaWhip");
		Colors.Add("Moccasin");
		Colors.Add("PeachPuff");
		Colors.Add("PaleGoldenrod");
		Colors.Add("Khaki");
		Colors.Add("DarkKhaki");

		ColorGroups["purple"] = new List<string>
		{
			"Lavender", "Thistle", "Plum", "Violet", "Orchid", "Fuchsia", "Magenta", "MediumOrchid", "MediumPurple",
			"RebeccaPurple", "BlueViolet", "DarkViolet", "DarkOrchid", "DarkMagenta", "Purple", "Indigo", "SlateBlue",
			"DarkSlateBlue", "MediumSlateBlue"
		};
		Colors.Add("Lavender");
		Colors.Add("Thistle");
		Colors.Add("Plum");
		Colors.Add("Violet");
		Colors.Add("Orchid");
		Colors.Add("Fuchsia");
		Colors.Add("Magenta");
		Colors.Add("MediumOrchid");
		Colors.Add("MediumPurple");
		Colors.Add("RebeccaPurple");
		Colors.Add("BlueViolet");
		Colors.Add("DarkViolet");
		Colors.Add("DarkOrchid");
		Colors.Add("DarkMagenta");
		Colors.Add("Purple");
		Colors.Add("Indigo");
		Colors.Add("SlateBlue");
		Colors.Add("DarkSlateBlue");
		Colors.Add("MediumSlateBlue");

		ColorGroups["green"] = new List<string>
		{
			"GreenYellow", "Chartreuse", "LawnGreen", "Lime", "LimeGreen", "PaleGreen", "LightGreen",
			"MediumSpringGreen", "SpringGreen", "MediumSeaGreen", "SeaGreen", "ForestGreen", "Green", "DarkGreen",
			"YellowGreen", "OliveDrab", "Olive", "DarkOliveGreen", "MediumAquamarine", "DarkSeaGreen", "LightSeaGreen",
			"DarkCyan", "Teal"
		};
		Colors.Add("GreenYellow");
		Colors.Add("Chartreuse");
		Colors.Add("LawnGreen");
		Colors.Add("Lime");
		Colors.Add("LimeGreen");
		Colors.Add("PaleGreen");
		Colors.Add("LightGreen");
		Colors.Add("MediumSpringGreen");
		Colors.Add("SpringGreen");
		Colors.Add("MediumSeaGreen");
		Colors.Add("SeaGreen");
		Colors.Add("ForestGreen");
		Colors.Add("Green");
		Colors.Add("DarkGreen");
		Colors.Add("YellowGreen");
		Colors.Add("OliveDrab");
		Colors.Add("Olive");
		Colors.Add("DarkOliveGreen");
		Colors.Add("MediumAquamarine");
		Colors.Add("DarkSeaGreen");
		Colors.Add("LightSeaGreen");
		Colors.Add("DarkCyan");
		Colors.Add("Teal");

		ColorGroups["blue"] = new List<string>
		{
			"Aqua", "Cyan", "LightCyan", "PaleTurquoise", "Aquamarine", "Turquoise", "MediumTurquoise", "DarkTurquoise",
			"CadetBlue", "SteelBlue", "LightSteelBlue", "PowderBlue", "LightBlue", "SkyBlue", "LightSkyBlue",
			"DeepSkyBlue", "DodgerBlue", "CornflowerBlue", "MediumSlateBlue", "RoyalBlue", "Blue", "MediumBlue",
			"DarkBlue", "Navy", "MidnightBlue"
		};
		Colors.Add("Aqua");
		Colors.Add("Cyan");
		Colors.Add("LightCyan");
		Colors.Add("PaleTurquoise");
		Colors.Add("Aquamarine");
		Colors.Add("Turquoise");
		Colors.Add("MediumTurquoise");
		Colors.Add("DarkTurquoise");
		Colors.Add("CadetBlue");
		Colors.Add("SteelBlue");
		Colors.Add("LightSteelBlue");
		Colors.Add("PowderBlue");
		Colors.Add("LightBlue");
		Colors.Add("SkyBlue");
		Colors.Add("LightSkyBlue");
		Colors.Add("DeepSkyBlue");
		Colors.Add("DodgerBlue");
		Colors.Add("CornflowerBlue");
		Colors.Add("MediumSlateBlue");
		Colors.Add("RoyalBlue");
		Colors.Add("Blue");
		Colors.Add("MediumBlue");
		Colors.Add("DarkBlue");
		Colors.Add("Navy");
		Colors.Add("MidnightBlue");

		ColorGroups["brown"] = new List<string>
		{
			"Cornsilk", "BlanchedAlmond", "Bisque", "NavajoWhite", "Wheat", "BurlyWood", "Tan", "RosyBrown",
			"SandyBrown", "Goldenrod", "DarkGoldenrod", "Peru", "Chocolate", "SaddleBrown", "Sienna", "Brown", "Maroon"
		};
		Colors.Add("Cornsilk");
		Colors.Add("BlanchedAlmond");
		Colors.Add("Bisque");
		Colors.Add("NavajoWhite");
		Colors.Add("Wheat");
		Colors.Add("BurlyWood");
		Colors.Add("Tan");
		Colors.Add("RosyBrown");
		Colors.Add("SandyBrown");
		Colors.Add("Goldenrod");
		Colors.Add("DarkGoldenrod");
		Colors.Add("Peru");
		Colors.Add("Chocolate");
		Colors.Add("SaddleBrown");
		Colors.Add("Sienna");
		Colors.Add("Brown");
		Colors.Add("Maroon");

		ColorGroups["white"] = new List<string>
		{
			"White", "Snow", "HoneyDew", "MintCream", "Azure", "AliceBlue", "GhostWhite", "WhiteSmoke", "SeaShell",
			"Beige", "OldLace", "FloralWhite", "Ivory", "AntiqueWhite", "Linen", "LavenderBlush", "MistyRose"
		};
		Colors.Add("White");
		Colors.Add("Snow");
		Colors.Add("HoneyDew");
		Colors.Add("MintCream");
		Colors.Add("Azure");
		Colors.Add("AliceBlue");
		Colors.Add("GhostWhite");
		Colors.Add("WhiteSmoke");
		Colors.Add("SeaShell");
		Colors.Add("Beige");
		Colors.Add("OldLace");
		Colors.Add("FloralWhite");
		Colors.Add("Ivory");
		Colors.Add("AntiqueWhite");
		Colors.Add("Linen");
		Colors.Add("LavenderBlush");
		Colors.Add("MistyRose");

		ColorGroups["gray"] = new List<string>
		{
			"Gainsboro", "LightGray", "Silver", "DarkGray", "Gray", "DimGray", "LightSlateGray", "SlateGray",
			"DarkSlateGray", "Black"
		};
		Colors.Add("Gainsboro");
		Colors.Add("LightGray");
		Colors.Add("Silver");
		Colors.Add("DarkGray");
		Colors.Add("Gray");
		Colors.Add("DimGray");
		Colors.Add("LightSlateGray");
		Colors.Add("SlateGray");
		Colors.Add("DarkSlateGray");
		Colors.Add("Black");

	}

	public static rgba_b IndianRed = new rgba_b(0xCD, 0x5C, 0x5C);
	public static rgba_b LightCoral = new rgba_b(0xF0, 0x80, 0x80);
	public static rgba_b Salmon = new rgba_b(0xFA, 0x80, 0x72);
	public static rgba_b DarkSalmon = new rgba_b(0xE9, 0x96, 0x7A);
	public static rgba_b LightSalmon = new rgba_b(0xFF, 0xA0, 0x7A);
	public static rgba_b Crimson = new rgba_b(0xDC, 0x14, 0x3C);
	public static rgba_b Red = new rgba_b(0xFF, 0x00, 0x00);
	public static rgba_b FireBrick = new rgba_b(0xB2, 0x22, 0x22);
	public static rgba_b DarkRed = new rgba_b(0x8B, 0x00, 0x00);
	public static rgba_b Pink = new rgba_b(0xFF, 0xC0, 0xCB);
	public static rgba_b LightPink = new rgba_b(0xFF, 0xB6, 0xC1);
	public static rgba_b HotPink = new rgba_b(0xFF, 0x69, 0xB4);
	public static rgba_b DeepPink = new rgba_b(0xFF, 0x14, 0x93);
	public static rgba_b MediumVioletRed = new rgba_b(0xC7, 0x15, 0x85);
	public static rgba_b PaleVioletRed = new rgba_b(0xDB, 0x70, 0x93);
	public static rgba_b Coral = new rgba_b(0xFF, 0x7F, 0x50);
	public static rgba_b Tomato = new rgba_b(0xFF, 0x63, 0x47);
	public static rgba_b OrangeRed = new rgba_b(0xFF, 0x45, 0x00);
	public static rgba_b DarkOrange = new rgba_b(0xFF, 0x8C, 0x00);
	public static rgba_b Orange = new rgba_b(0xFF, 0xA5, 0x00);
	public static rgba_b Gold = new rgba_b(0xFF, 0xD7, 0x00);
	public static rgba_b Yellow = new rgba_b(0xFF, 0xFF, 0x00);
	public static rgba_b LightYellow = new rgba_b(0xFF, 0xFF, 0xE0);
	public static rgba_b LemonChiffon = new rgba_b(0xFF, 0xFA, 0xCD);
	public static rgba_b LightGoldenrodYellow = new rgba_b(0xFA, 0xFA, 0xD2);
	public static rgba_b PapayaWhip = new rgba_b(0xFF, 0xEF, 0xD5);
	public static rgba_b Moccasin = new rgba_b(0xFF, 0xE4, 0xB5);
	public static rgba_b PeachPuff = new rgba_b(0xFF, 0xDA, 0xB9);
	public static rgba_b PaleGoldenrod = new rgba_b(0xEE, 0xE8, 0xAA);
	public static rgba_b Khaki = new rgba_b(0xF0, 0xE6, 0x8C);
	public static rgba_b DarkKhaki = new rgba_b(0xBD, 0xB7, 0x6B);
	public static rgba_b Lavender = new rgba_b(0xE6, 0xE6, 0xFA);
	public static rgba_b Thistle = new rgba_b(0xD8, 0xBF, 0xD8);
	public static rgba_b Plum = new rgba_b(0xDD, 0xA0, 0xDD);
	public static rgba_b Violet = new rgba_b(0xEE, 0x82, 0xEE);
	public static rgba_b Orchid = new rgba_b(0xDA, 0x70, 0xD6);
	public static rgba_b Fuchsia = new rgba_b(0xFF, 0x00, 0xFF);
	public static rgba_b Magenta = new rgba_b(0xFF, 0x00, 0xFF);
	public static rgba_b MediumOrchid = new rgba_b(0xBA, 0x55, 0xD3);
	public static rgba_b MediumPurple = new rgba_b(0x93, 0x70, 0xDB);
	public static rgba_b RebeccaPurple = new rgba_b(0x66, 0x33, 0x99);
	public static rgba_b BlueViolet = new rgba_b(0x8A, 0x2B, 0xE2);
	public static rgba_b DarkViolet = new rgba_b(0x94, 0x00, 0xD3);
	public static rgba_b DarkOrchid = new rgba_b(0x99, 0x32, 0xCC);
	public static rgba_b DarkMagenta = new rgba_b(0x8B, 0x00, 0x8B);
	public static rgba_b Purple = new rgba_b(0x80, 0x00, 0x80);
	public static rgba_b Indigo = new rgba_b(0x4B, 0x00, 0x82);
	public static rgba_b SlateBlue = new rgba_b(0x6A, 0x5A, 0xCD);
	public static rgba_b DarkSlateBlue = new rgba_b(0x48, 0x3D, 0x8B);
	public static rgba_b GreenYellow = new rgba_b(0xAD, 0xFF, 0x2F);
	public static rgba_b Chartreuse = new rgba_b(0x7F, 0xFF, 0x00);
	public static rgba_b LawnGreen = new rgba_b(0x7C, 0xFC, 0x00);
	public static rgba_b Lime = new rgba_b(0x00, 0xFF, 0x00);
	public static rgba_b LimeGreen = new rgba_b(0x32, 0xCD, 0x32);
	public static rgba_b PaleGreen = new rgba_b(0x98, 0xFB, 0x98);
	public static rgba_b LightGreen = new rgba_b(0x90, 0xEE, 0x90);
	public static rgba_b MediumSpringGreen = new rgba_b(0x00, 0xFA, 0x9A);
	public static rgba_b SpringGreen = new rgba_b(0x00, 0xFF, 0x7F);
	public static rgba_b MediumSeaGreen = new rgba_b(0x3C, 0xB3, 0x71);
	public static rgba_b SeaGreen = new rgba_b(0x2E, 0x8B, 0x57);
	public static rgba_b ForestGreen = new rgba_b(0x22, 0x8B, 0x22);
	public static rgba_b Green = new rgba_b(0x00, 0x80, 0x00);
	public static rgba_b DarkGreen = new rgba_b(0x00, 0x64, 0x00);
	public static rgba_b YellowGreen = new rgba_b(0x9A, 0xCD, 0x32);
	public static rgba_b OliveDrab = new rgba_b(0x6B, 0x8E, 0x23);
	public static rgba_b Olive = new rgba_b(0x80, 0x80, 0x00);
	public static rgba_b DarkOliveGreen = new rgba_b(0x55, 0x6B, 0x2F);
	public static rgba_b MediumAquamarine = new rgba_b(0x66, 0xCD, 0xAA);
	public static rgba_b DarkSeaGreen = new rgba_b(0x8F, 0xBC, 0x8B);
	public static rgba_b LightSeaGreen = new rgba_b(0x20, 0xB2, 0xAA);
	public static rgba_b DarkCyan = new rgba_b(0x00, 0x8B, 0x8B);
	public static rgba_b Teal = new rgba_b(0x00, 0x80, 0x80);
	public static rgba_b Aqua = new rgba_b(0x00, 0xFF, 0xFF);
	public static rgba_b Cyan = new rgba_b(0x00, 0xFF, 0xFF);
	public static rgba_b LightCyan = new rgba_b(0xE0, 0xFF, 0xFF);
	public static rgba_b PaleTurquoise = new rgba_b(0xAF, 0xEE, 0xEE);
	public static rgba_b Aquamarine = new rgba_b(0x7F, 0xFF, 0xD4);
	public static rgba_b Turquoise = new rgba_b(0x40, 0xE0, 0xD0);
	public static rgba_b MediumTurquoise = new rgba_b(0x48, 0xD1, 0xCC);
	public static rgba_b DarkTurquoise = new rgba_b(0x00, 0xCE, 0xD1);
	public static rgba_b CadetBlue = new rgba_b(0x5F, 0x9E, 0xA0);
	public static rgba_b SteelBlue = new rgba_b(0x46, 0x82, 0xB4);
	public static rgba_b LightSteelBlue = new rgba_b(0xB0, 0xC4, 0xDE);
	public static rgba_b PowderBlue = new rgba_b(0xB0, 0xE0, 0xE6);
	public static rgba_b LightBlue = new rgba_b(0xAD, 0xD8, 0xE6);
	public static rgba_b SkyBlue = new rgba_b(0x87, 0xCE, 0xEB);
	public static rgba_b LightSkyBlue = new rgba_b(0x87, 0xCE, 0xFA);
	public static rgba_b DeepSkyBlue = new rgba_b(0x00, 0xBF, 0xFF);
	public static rgba_b DodgerBlue = new rgba_b(0x1E, 0x90, 0xFF);
	public static rgba_b CornflowerBlue = new rgba_b(0x64, 0x95, 0xED);
	public static rgba_b MediumSlateBlue = new rgba_b(0x7B, 0x68, 0xEE);
	public static rgba_b RoyalBlue = new rgba_b(0x41, 0x69, 0xE1);
	public static rgba_b Blue = new rgba_b(0x00, 0x00, 0xFF);
	public static rgba_b MediumBlue = new rgba_b(0x00, 0x00, 0xCD);
	public static rgba_b DarkBlue = new rgba_b(0x00, 0x00, 0x8B);
	public static rgba_b Navy = new rgba_b(0x00, 0x00, 0x80);
	public static rgba_b MidnightBlue = new rgba_b(0x19, 0x19, 0x70);
	public static rgba_b Cornsilk = new rgba_b(0xFF, 0xF8, 0xDC);
	public static rgba_b BlanchedAlmond = new rgba_b(0xFF, 0xEB, 0xCD);
	public static rgba_b Bisque = new rgba_b(0xFF, 0xE4, 0xC4);
	public static rgba_b NavajoWhite = new rgba_b(0xFF, 0xDE, 0xAD);
	public static rgba_b Wheat = new rgba_b(0xF5, 0xDE, 0xB3);
	public static rgba_b BurlyWood = new rgba_b(0xDE, 0xB8, 0x87);
	public static rgba_b Tan = new rgba_b(0xD2, 0xB4, 0x8C);
	public static rgba_b RosyBrown = new rgba_b(0xBC, 0x8F, 0x8F);
	public static rgba_b SandyBrown = new rgba_b(0xF4, 0xA4, 0x60);
	public static rgba_b Goldenrod = new rgba_b(0xDA, 0xA5, 0x20);
	public static rgba_b DarkGoldenrod = new rgba_b(0xB8, 0x86, 0x0B);
	public static rgba_b Peru = new rgba_b(0xCD, 0x85, 0x3F);
	public static rgba_b Chocolate = new rgba_b(0xD2, 0x69, 0x1E);
	public static rgba_b SaddleBrown = new rgba_b(0x8B, 0x45, 0x13);
	public static rgba_b Sienna = new rgba_b(0xA0, 0x52, 0x2D);
	public static rgba_b Brown = new rgba_b(0xA5, 0x2A, 0x2A);
	public static rgba_b Maroon = new rgba_b(0x80, 0x00, 0x00);
	public static rgba_b White = new rgba_b(0xFF, 0xFF, 0xFF);
	public static rgba_b Snow = new rgba_b(0xFF, 0xFA, 0xFA);
	public static rgba_b HoneyDew = new rgba_b(0xF0, 0xFF, 0xF0);
	public static rgba_b MintCream = new rgba_b(0xF5, 0xFF, 0xFA);
	public static rgba_b Azure = new rgba_b(0xF0, 0xFF, 0xFF);
	public static rgba_b AliceBlue = new rgba_b(0xF0, 0xF8, 0xFF);
	public static rgba_b GhostWhite = new rgba_b(0xF8, 0xF8, 0xFF);
	public static rgba_b WhiteSmoke = new rgba_b(0xF5, 0xF5, 0xF5);
	public static rgba_b SeaShell = new rgba_b(0xFF, 0xF5, 0xEE);
	public static rgba_b Beige = new rgba_b(0xF5, 0xF5, 0xDC);
	public static rgba_b OldLace = new rgba_b(0xFD, 0xF5, 0xE6);
	public static rgba_b FloralWhite = new rgba_b(0xFF, 0xFA, 0xF0);
	public static rgba_b Ivory = new rgba_b(0xFF, 0xFF, 0xF0);
	public static rgba_b AntiqueWhite = new rgba_b(0xFA, 0xEB, 0xD7);
	public static rgba_b Linen = new rgba_b(0xFA, 0xF0, 0xE6);
	public static rgba_b LavenderBlush = new rgba_b(0xFF, 0xF0, 0xF5);
	public static rgba_b MistyRose = new rgba_b(0xFF, 0xE4, 0xE1);
	public static rgba_b Gainsboro = new rgba_b(0xDC, 0xDC, 0xDC);
	public static rgba_b LightGray = new rgba_b(0xD3, 0xD3, 0xD3);
	public static rgba_b Silver = new rgba_b(0xC0, 0xC0, 0xC0);
	public static rgba_b DarkGray = new rgba_b(0xA9, 0xA9, 0xA9);
	public static rgba_b Gray = new rgba_b(0x80, 0x80, 0x80);
	public static rgba_b DimGray = new rgba_b(0x69, 0x69, 0x69);
	public static rgba_b LightSlateGray = new rgba_b(0x77, 0x88, 0x99);
	public static rgba_b SlateGray = new rgba_b(0x70, 0x80, 0x90);
	public static rgba_b DarkSlateGray = new rgba_b(0x2F, 0x4F, 0x4F);
	public static rgba_b Black = new rgba_b(0x00, 0x00, 0x00);

};

public partial class HtmlColors
{ 
	public static rgba_b GetColor(string name)
	{
		FieldInfo f = typeof(HtmlColors).GetField(name, BindingFlags.Static | BindingFlags.Public);
		if (f == null || f.FieldType != typeof(rgba_b)) throw new Exception($"Color \"{name}\" not found ");
		return (rgba_b)f.GetValue(null);
	}
}
#!/usr/bin/env bash
# From a configured NewAge workspace with all three repositories built.
set -euo pipefail
repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
scratch="$(mktemp -d)"
trap 'rm -rf -- "$scratch"' EXIT
cd "$scratch"

consumer() (
    local name="$1" offering="$2" project="$1.csproj"
    dotnet new console -n "$name" -f net10.0 --no-restore </dev/null
    cd "$name"
    cat >Program.cs
    cp "$project" ../original
    newage_csproj apply "$project" "$offering" --source --repo NewLib
    cp "$project" ../source
    cp ../original "$project"
    newage_csproj apply "$project" "$offering"
    cmp ../source "$project"
    if [[ "$offering" == NewLib ]]; then
        cp ../original "$project"
        csproj_apply_manifest "$project" "$repo/DotNet/Libs/NewLib/NewLib/NewLib.cs_proj.json" \
            --catalog "$repo/DotNet/Libs/Lightning.V1/Lightning.V1"
        cmp ../source "$project"
    fi
    newage_csproj apply "$project" Lightning.V1
    cmp ../source "$project"
    dotnet run
)

consumer LightningGuest Lightning.V1 <<'CS'
if (Lightning.Modulo.Add(5, 3, 7) != 1) throw new Exception("Modulo failed");
Console.WriteLine(new Lightning.V1.Tape("Lightning").Name);
CS

consumer CoreGuest NewLib <<'CS'
if (NewLib.Numeric.Clamp(2.0) != 1 || Lightning.Modulo.Mul(3, 4, 5) != 2)
    throw new Exception("Core calculation failed");
CS

consumer SkiaGuest NewLib_Crystal <<'CS'
using NewLib_Skia;
var image = NewLib.Eisel.CreateEisel(2, 2, typeof(NewLib.BEisel));
var color = NewLib_SK.SKColorFromHex("#1234AB");
PixDataEisel.WithBitmapView(image, bitmap => bitmap.Erase(color));
var read = PixDataEisel.WithBitmapView(image, bitmap => bitmap.GetPixel(1, 1));
if (read != color) throw new Exception("Image round trip failed");
Console.WriteLine(read);
CS

consumer GLGuest GLInterop <<'CS'
if (GLInterop.GLInteropContext.IsInitialized) throw new Exception("Unexpected GL context");
if (!CrystalOpenGL.GLPixFormatMap.TryGetUploadFormat("rgba:int8", out var format, out _, out _))
    throw new Exception("Pixel mapping failed");
Console.WriteLine(format);
CS

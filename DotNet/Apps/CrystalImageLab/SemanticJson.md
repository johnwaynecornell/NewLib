# Semantic JSON and artistic interchange

**Treatment → Palette ▸** opens a graphical palette browser (Ion, Moonlight,
Ember, Metal, Prismatic Aura, Celestial Plasma) and Load/Save/Copy/Paste JSON
actions. Prismatic Aura and Celestial Plasma retain their authored domains
(−64 to 8 and −32 to 12), extended RGB values and endpoint policies; selecting
either leaves both source palette scales unchanged. The preview uses the actual
numerical palette domain (including resolved anchors outside the authored
domain). White filled circles denote anchored stops; open circles denote
distributed stops. Both are centered in the strip. Numeric zero and one have
separate edge ticks where in range. Transparency is shown on a checkerboard.
Drag anchored markers as before.

**Preset ▸** beside Defaults/Apply exchanges complete portable operation
configurations. A preset load selects and configures the target operation,
but never applies it to a document. Path Art retains both source configurations,
independent palette scales, active interpretation, placement, geometric detail,
palette and opacity. The historical semantic operation ID is `typeset`, regardless
of the display name. CrossWave and Resize are also supported, as are the other
operations with portable semantic parameters. Interpolate is excluded from
save/copy: a secondary document handle is not a portable value. Loading a
portable preset may switch away from Interpolate.

The file popup accepts a full or relative path, including spaces and Unicode.
Save requires a new destination; it writes a temporary file in the same
directory and moves it without replacing an existing file. UTF-8 files and
clipboard JSON are limited to 4 MiB. Copy is ordinary JSON text as well as
typed JSON when the clipboard service supports it. Paste accepts the requested
vendor type, generic JSON or ordinary text; format and version are validated
regardless of transport. Use the file actions for durable archival.

## Version 1 document conventions

A complete standalone palette:

```json
{
  "format": "NewLib.Palette",
  "version": 1,
  "name": "Astral Crystal",
  "value": {
    "domain": { "minimum": -12, "maximum": 12 },
    "lowerBoundary": "Transparent",
    "upperBoundary": "Hold",
    "stops": [
      { "position": -12, "color": [0.1, 0.02, 0.2, 0.0] },
      { "position": null, "color": [0.6, 0.1, 0.9, 0.8] },
      { "position": 0, "color": [1.2, 1.1, 0.8, 1.0] }
    ]
  }
}
```

A complete Path Art preset:

```json
{
  "format": "CrystalImageLab.OperationPreset",
  "version": 1,
  "name": "Illuminated Ornament",
  "operation": "typeset",
  "parameters": {
    "geometry-source": "Svg",
    "svg-source": "<svg viewBox='0 0 100 100'><path d='M10 10 L90 10 L50 90 Z'/></svg>",
    "svg-size": 0.55,
    "interpretation": "Centerline",
    "text-palette-scale": 2.75,
    "svg-palette-scale": 0.61,
    "text": "The Art of Discovery\n雪",
    "family": "serif",
    "style": "Regular",
    "size": 120,
    "letter-spacing": 0,
    "line-spacing": 1.1,
    "alignment": "Center",
    "geometric-detail": 0.8,
    "fit": true,
    "x": 0.5,
    "y": 0.5,
    "rotation": 0,
    "anchor": "Center",
    "opacity": 0.75,
    "treatment": {
      "domain": { "minimum": -12, "maximum": 12 },
      "lowerBoundary": "Transparent",
      "upperBoundary": "Hold",
      "stops": [
        { "position": -12, "color": [0.1, 0.02, 0.2, 0.0] },
        { "position": null, "color": [0.6, 0.1, 0.9, 0.8] },
        { "position": 0, "color": [1.2, 1.1, 0.8, 1.0] }
      ]
    }
  }
}
```

Names are descriptive, not semantic identity. Every parameter is required;
unknown, missing or duplicate identifiers/properties, invalid values, wrong
document type or unsupported version are rejected. Palette positions are
authored nullable doubles, not resolved positions; colors are finite RGBA
double arrays and may contain extended RGB. Resize border colors use RGBA
float arrays. Enum names are strings. No CLR activation information, caches,
UI selection, editor drafts, FEisel or document handles are stored. Fonts
are resolved on the receiving machine; different font availability can change
artwork.

## Restoration and coordination

The composer uses JWCEssentials ParameterJson to prepare all assignments
before changing the operation. Resize additionally validates the complete
dimensions; SVG markup is validated by the normal parameter validator even
when inactive. Invalid presets do not change the selected operation or values.
A successful commit synchronizes editors and withdraws drafts, including
unchanged values. The CrossWave equality link is disengaged for unequal
restored values; Resize aspect linking is disengaged to preserve dimensions.
Links are presentation policy, not persisted semantic values. Preview polling
observes the completed configuration, and existing cache keys decide what
geometry/field coverage can be reused. Palette restoration does not replace
placement or scale. Commit is not a general transaction for arbitrary external
setters: the application uses its own stored parameters with validated values.

## Maintainer smoke (Wayland and Windows)

1. Rebuild all three managed repos in dependency order; rebuild the Windows
   native CrystalCatalystLibrary for typed clipboard registration.
2. Choose Palette, scroll and select Metal; inspect centered open/filled
   markers, unequal stop spacing, zero/one ticks and alpha. Drag an anchor,
   change a distributed stop, and resize wide/narrow. Dismiss via Escape/outside.
3. Copy palette JSON; paste into a text editor; modify a valid position/color,
   copy back, paste and verify preview. Try a malformed/incorrect-format JSON;
   the last valid treatment should remain.
4. Save to a Unicode path with spaces; load it, then try saving to the existing
   path and confirm no overwrite. Try malformed or missing files.
5. Author both typography and SVG (different scales), choose one, copy/save
   preset, change both sources and palette, load/paste; verify restored values,
   preview and explicit Apply. Try a wrong-type or incomplete preset.
6. Repeat with CrossWave unequal amplitudes and Resize dimensions/extended
   border color; verify links do not rewrite restored values. Confirm
   Interpolate cannot save a live secondary-image handle.
7. With the native clipboard backend, check text copy to an external editor
   and vendor-format exchange between app windows; paste after the source
   closes. Check keyboard navigation, popup dismissal and window closure.

The action popup is intentionally modest application-local composition of
CrystalPopupHost, CrystalList and CrystalLayoutHost, not a new reusable
object hierarchy or preset catalogue. PaletteStrip is shared with the editor;
further presentation promotion and Ion stylization remain follow-up work.

The existing headless `CrystalImageLab --path-art-specimen NEW_OUTPUT_DIRECTORY 4`
also writes `palette-editor.png` and `palette-browser.png` for visual inspection.

## Readable compact exports

Copy and Save use JWCEssentials' reusable `JsonFormatting.Compact` at the
interchange boundary. Small semantic objects (such as a palette domain or stop)
and scalar arrays (including RGBA) stay together on a line when they fit the
default 120-character soft width. Structural objects and collections remain
indented. Long strings and full-precision numbers are never shortened.

Conventional version-1 JSON and the compact presentation restore identically.
No field names, format names, versions, codecs or parameter contracts changed.
Core NewLib's `PaletteJson.Capture` still offers its conventional serialization;
a headless consumer that references JWCEssentials can format that result with
`JsonFormatting.Compact` when desired, without giving NewLib a new dependency.

Palette and operation preset clipboard descriptors are owned by ImageLab. CrystalCatalyst transports the same published MIME identities, with explicit generic JSON and plain-text fallbacks; no JSON schema or file format changed.

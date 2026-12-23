# CrystalImageLab — artistic typography · December 23, 2026

NewLib adds arbitrary-domain immutable palette definitions, a reusable
CrystalPaletteEditor and a Typeset operation powered by NewLib PathAdapter.
Artists can explore outline, interior and exterior colors before applying
text to an independent floating-point document.

After merge, synchronize and rebuild managed consumers:

```bash
newage_refresh.sh
newage_all_build_managed.sh Debug
newage_test.sh managed NewLib Debug
CrystalImageLab
```

Only NewLib changes. Existing compatible staged JWCEssentials and
CrystalCatalystLibrary assemblies are sufficient; no native ABI or manifest
requirements change. See the [application guide](DotNet/Apps/CrystalImageLab/Typography.md)
and [palette documentation](DotNet/Libs/NewLib/NewLib_Crystal/PaletteDefinitions.md).

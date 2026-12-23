# Introducing CrystalKaleidoscope · December 23, 2026

NewLib welcomes **[CrystalKaleidoscope — Living Light](DotNet/Apps/CrystalKaleidoscope/README.md)**,
an interactive generative art instrument. Open it and watch an evolving
composition of original SVG forms, reflected through radial mirrors. Grab the
artwork to explore it, change the optics, motion, shapes, patterns and colors,
or pause and capture a PNG of a composition you love.

CrystalKaleidoscope is also an independent example of the promoted described
parameters, composable Crystal parameter editors, CrystalTabs, RGBA editing
and named-color selection. Its source is available under
[DotNet/Apps/CrystalKaleidoscope](DotNet/Apps/CrystalKaleidoscope/).

## Try it

After the merge, from an entered NewAge workspace with compatible native builds:

```bash
newage_refresh.sh &&
newage_all_build_managed.sh Debug
```

Then launch:

```bash
CrystalKaleidoscope
```

OpenGL presentation is the default, with automatic CPU fallback. Use
`CrystalKaleidoscope --cpu` to explicitly select CPU presentation, or
`CrystalKaleidoscope --benchmark` for headless rendering measurements.
Press F11 for artwork-only presentation and Escape to return to the studio.

No new native ABI or workspace repository dependency is introduced. The
application consumes the existing CrystalOpenGL offering. Build and stage
JWCEssentials, CrystalCatalystLibrary and NewLib in dependency order if using
a partial workspace; compatible current native builds may be reused.

NewLib's registered managed tests include CrystalKaleidoscope:

```bash
newage_test.sh managed NewLib Debug
```

See the [application README](DotNet/Apps/CrystalKaleidoscope/README.md) for
controls, optical geometry, examples, performance considerations and
Wayland/Windows smoke instructions.

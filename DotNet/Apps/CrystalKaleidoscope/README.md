# CrystalKaleidoscope — Living Light

An original generative art instrument. A continuously renewing source tile
of ornamental SVG paths is viewed through alternating radial reflections.
Open it, grab the art, and explore. No images or other assets are required.

## Launch

In a configured NewAge workspace with current JWCEssentials and
CrystalCatalystLibrary staged, build NewLib and run its staged launcher:

```bash
# From NewLib
./Dev/build_managed.sh Debug
CrystalKaleidoscope
newage_test.sh managed NewLib Debug
```

The application and its xUnit tests are in CrystalKaleidoscope.sln. NewAge
registers the test project through managed-tests.json and stages the launcher on both platforms.
No application authoring manifest or new Crystal native artifact is required.
The interactive launcher uses the existing CrystalOpenGL offering by default
(OpenGL 3.3 at runtime); use `CrystalKaleidoscope --cpu` for the original CPU
presenter, or `--gl` to explicitly select the default. Initialization or
presentation failure is reported and falls back to CPU for that window.
Headless preview and benchmark remain CPU-only and do not initialize GL.

## Studio

- **Pause / Play** stops or resumes both life and automatic motion. Dragging
  works even while paused. A move cursor identifies the artwork.
- **Optics**: mirror pairs (1–16, i.e. 2–32 sectors), magnification,
  aperture and source orientation in turns. Angles can be adjusted live.
- **Motion**: automatic glide, segment duration, destination radius in
  source tile widths, and clockwise or counterclockwise turns per second.
  Disabling automatic motion freezes origin and continuous rotation, not life.
- **Shapes**: choose mixed or individual original forms; tune population,
  source-relative size, treatment (fill, outline, both, contours, radial /
  linear stripes), density and outline thickness. Lifecycle stages are seconds.
  New instances capture lifecycle durations at birth. Treatments and size
  modify existing instances visually without recreating their identities.
- **Palette**: Jewel, Ember, Botanical, Moonlight and Custom; the RGBA editor
  provides direct channel input, sliders, RGB linking and named colors.
  Custom tint yields a small palette of channel permutations; choose Custom
  to see it. The seed field rebuilds the source at its initial age distribution.
- **Grade**: enable nondestructive output hue rotation, saturation and RGB
  multiplication. Alpha is deliberately unused in the multiplier. Display
  colors are projected into the output's 8-bit range; source artwork is
  unaffected by grade. Disabled and identity settings bypass the filter.
- **Regenerate** increments the seed and creates a new composition without
  disturbing motion. Enter the previous seed to reproduce the initial tile.
  **Reset motion** restores the origin and rotation and a seeded trajectory,
  leaving source instances and ages untouched.
- **Capture PNG** (Ctrl+S) writes the current artwork, not the controls, at
  the current artwork allocation, to a timestamped filename in the launch
  directory. The absolute path is reported in status and on stdout. Existing
  files cannot be overwritten (exclusive CreateNew).
- **Artwork only** (F11, Escape to leave) withdraws the studio and fills the
  client area. Maximize the native window for an unobstructed presentation.
  CrystalPanelWindow has no portable fullscreen contract at this time;
  this mode deliberately does not change native window styles.

The source preview shows one tile and the wrapped sampling origin. The
studio uses a side dock when wide and a lower dock when narrow; maximize for
access to all controls. On small allocations the preview is omitted and
control rows compress. Tabs retain settings, and their overflow is handled by
CrystalTabs.

## Optical contract

Coordinates are y-down, positive angles clockwise. Let destination d be
relative to the artwork center in units of the shorter viewport dimension.
For mirror pairs m, N = 2m, a = Tau/N. Subtract aperture angle and reduce
modulo 2a; fold the second half of that interval back by 2a - theta.
The folded radius is |d| / magnification. Rotate this canonical vector by
source orientation plus instantaneous automatic rotation, then add the
unwrapped source origin. Only sampling reduces the result modulo one tile.

At a spoke the neighboring sectors map to identical source coordinates.
The origin maps exactly to the source origin. Rotating by a complete turn
does not change the mapping. The inverse branch used for rendering rotates
by aperture + (i + i%2)*a and reflects Y for odd sectors. This is not a
general inverse of the many-to-one kaleidoscope.

Rendering uses native Skia raster operations: repeated tile shader with
linear sampling, clipped sector paths with hard clip ownership, and
reflected canvas transforms. This avoids per-pixel trigonometry and
full-resolution FEisel conversion. Tests compare every pixel of a small
asymmetric tile presentation against the mathematical fold and NewLib's
wrapped FEisel bilinear sampling, including one mirror pair and 32 sectors.

## Wrapping, lifecycle and motion

Shapes use normalized SVG path geometry, parsed once and shared by instances.
The artist can change the treatment independently of the SVG path. Fills
use radial gradients; stripe patterns clip to the path; contours reuse scaled
geometry. Copies of shapes near edges and corners are drawn into the opposite
sides of the tile. This is separate from the repeated shader's wrapped samples.

Source generation uses a seeded Random and chronological expiration events,
including deterministic tie order. Each slot has an initial seeded age and
is replaced at its exact expiration time. Opacity uses smoothstep fade-in and
decay; population is bounded by the shape setting. Equivalent simulation
conditions give the same sequence independent of time-step partition (subject
to ordinary floating-point precision, and runtime Random implementation).

Motion has independent seeded randomness. Each segment smoothsteps from the
current unwrapped origin to a nearby random target. Duration and reach changes
take effect at the next segment. Source rotation and origin are instantaneous
simulation state, not parameter assignments. In a grab, preserve
origin + folded(start) = currentOrigin + folded(current), where fold includes
magnification and source angle. Crossing a spoke naturally reverses the folded
angular component. Optical edits rebase the active grab; resize or layout
withdrawal ends capture. Release starts the next glide at the grabbed origin.
Pause does not disable grabbing.

## Infrastructure inventory and composition

- NewLib Pnt.Th and Pnt.d provide polar direction/radius; Pnt.Rotate and
  AsLineRelative/LineRelative provide coordinate frame transforms. The
  symmetric fold uses Th/d directly because it is piecewise angular rather
  than a single affine matrix. The existing JWC matrix library is useful for
  general transforms but Skia's canvas affine concatenation directly expresses
  each sector and avoids translating between matrix conventions.
- SpatialSampling provides wrapped alpha-weighted FEisel bilinear sampling
  with pixel centers at integers. The opaque artistic source is a Skia bitmap;
  using its tile shader is cheaper than a floating image per frame. The test
  oracle explicitly converts shader-edge coordinates to FEisel centers (-0.5).
- SvgSkiaRenderer can draw an already-loaded SKSvg.Picture with a transform.
  For reusable shape geometry, SKPath.ParseSvgPathData directly realizes the
  original path (no per-instance SVG document parsing).
- CrystalPanelWindow/CrystalLayoutHost provide native callback routing,
  resizing, idle, capture, clipboard and rendering. The existing
  PresentOverride/GLWindowPixDataPresenter uploads the borrowed packed RGBA8
  raster frame synchronously. ReleasePresenter disposes it before native
  window teardown. No changes to the raster artwork, optics or capture path
  are necessary; OpenGL accelerates presentation, not source/sector rendering.
- CrystalTabs supplies the independent dock pages; the parent owns borrowed
  headers/content and disposes them after withdrawing tabs.
- Parameter<T> from JWCEssentials is authoritative. The Studio owns
  immutable OpticalSettings, MotionSettings, ShapeSettings, PatternSettings,
  LifecycleSettings and ColorSettings. A local CompoundEditor<T> uses
  the public optional CrystalParameterEditor implementation and direct
  member proposals (latest record with changed member), not child parameters.
  Every edit proposes one validated whole record. The studio-owned
  CrystalParameterEditors catalog supplies typed compound editors, automatic
  enum choices, named integer stepper and the NewLib_Crystal RGBA editor.
  Page composition depends on ICrystalParameterEditorSource; its labels and
  arrangement are separate from semantic metadata. The named-color popup
  supplies an entire RGBA value and is dismissed on page changes.
- Future reusable discoveries: generic member projections need an explicit
  notification/normalization contract; this application's simple member
  slider/choice composition does not require a new public binding layer.
  A portable fullscreen option may be useful in CrystalPanelWindow someday.

## Performance

Source rasterization reuses one 768x768 bitmap/canvas and six realized paths.
Life and motion advance in elapsed seconds; source raster updates are limited
to about 15 Hz, display requests to 30 Hz (interactive pointer events can
request more). A long UI stall advances at most 250 ms on recovery to avoid
abrupt jumps after suspend. The numerical simulation itself accepts elapsed
seconds exactly. No per-frame full-resolution intermediate is required
beyond the existing panel frame. PNG capture allocates one independent frame.

For repeatable, headless inspection:

```bash
CrystalKaleidoscope --preview Jewel.png
CrystalKaleidoscope --preview Ember.png --palette Ember --pairs 4 --seed 204 --seconds 7
CrystalKaleidoscope --studio-preview Studio.png
CrystalKaleidoscope --benchmark
```

The preview commands are fixed-size development specimens, not an independent
high-resolution export system. Benchmark reports CPU simulation/source/optics
time at 800x600, 1280x720, 1920x1080; it reports elapsed and process CPU
time and excludes native presentation and UI. It also reports simulation,
source (including frames where regeneration is skipped), and optics/flush
elapsed time per display frame to identify where further optimization belongs.
Each resolution starts with the same seeded scene and warm-up sequence. Scratch is a constrained Linux
execution environment; measure on the actual workstation before judging the
30 Hz target. High mirror counts, large windows and dense patterned shapes
can reduce the presentation rate. The CPU raster renderer prioritizes
correctness and responsive manual exploration; further profiling may warrant
a different presentation strategy.

## Wayland and Windows smoke

1. Launch the studio; confirm `Presentation: OpenGL` on stdout (or a
   reported CPU fallback), then repeat with `--cpu`. Verify a visible evolving
   composition in both modes and compare cadence, resize and closure.
2. Pause, drag across several spokes and release; the reflected image follows
   the hand, and life does not advance while paused. Resume and verify smooth
   glide from the grabbed origin. Disable automatic motion to isolate renewal.
3. Set pairs to 1, 6 and 16, magnification to both ends, and vary rotations.
   Check symmetry and lack of persistent spoke seams; resize during dragging.
4. Change forms, treatments, density, size, lifecycle and palette. Try Custom,
   named-color popup, Escape, text entry, RGB linking, grade and reset.
5. Change seed, regenerate and reset motion; confirm independent semantics.
6. Capture PNG, reopen in CrystalImageLab and compare the artwork. Use
   F11/Escape, maximize, narrow the window, switch tabs and close during motion
   or capture. Confirm no shutdown exceptions.
7. Run registered NewAge managed tests. Native interaction and frame cadence
   are platform-sensitive; headless tests cannot substitute for this smoke.

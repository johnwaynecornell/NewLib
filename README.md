# NewLib

[New · CrystalImageLab Path Art](DotNet/Apps/CrystalImageLab/PathArt.md) — SVG geometry, centerline treatment and independent palette scale.
[Semantic JSON and artistic interchange](DotNet/Apps/CrystalImageLab/SemanticJson.md) — portable palettes and operation presets.

[Prepared fill classification](DotNet/Libs/NewLib/NewLib_Crystal/PreparedFill.md) — original-curve integer-sample classification without an area-sized mask.

[New · Adaptive PathAdapter expansion](docs/PathAdapterDetail.md) — independent flatness and chord-length constraints, artistic geometric detail and diagnostic comparisons.

[New · PathAdapter spatial normalization](docs/PathAdapterSpatial.md) — resolved geometry, composition and conservative influence grouping.

[Artistic typography](NOTICE.20261223.ArtisticTypography.md) — distance-field lettering and arbitrary-domain palettes.

[New · CrystalKaleidoscope — Living Light](NOTICE.20261223.CrystalKaleidoscope.md) — an interactive generative art instrument.

[Upgrade notice · Infrastructure promotion](NOTICE.20261221.InfrastructurePromotion.md) — coordinated managed rebuild.

[CrystalImageLab](DotNet/Apps/CrystalImageLab/README.md) now consumes the promoted controls, binding types and [RGBA parameter editor](DotNet/Libs/NewLib/NewLib_Crystal/ColorParameterEditors.md).

NewLib is a family of .NET 10 libraries that provide mathematical primitives, image-buffer management, a low-level utility substrate, and an OpenGL rendering layer, all targeting the NewAge workspace ecosystem.

---

## Applications

- [CrystalKaleidoscope](DotNet/Apps/CrystalKaleidoscope/README.md) — a living, interactive generative art instrument built on the promoted Crystal editors.

- [CrystalImageLab](DotNet/Apps/CrystalImageLab/README.md) — a Crystal-based
  floating-point image workspace (Ion theme). See the
  [image-processing inventory](docs/CrystalImageLab-Inventory.md) for the
  existing primitives and future reuse opportunities.

## Relationship to the NewAge workspace

NewLib sits on top of two workspace repos:

| Upstream repo | What NewLib uses |
|---|---|
| **JWCEssentials** | `JWCEssentials.net.dll` — core NewAge .NET bindings |
| **CrystalCatalystLibrary** | `CrystalCatalystLibrary.net.dll`, `CrystalOpenGL.dll`, `CrystalSkia.net.dll` — cross-platform windowing and Skia rendering |

These deps are declared in `Dev/NewAgeDeps.lst` and resolved through the workspace lane at  
`$NewAge/DotNet/Libs/lib/<Configuration>/<TargetFramework>/`.

---

## Configure a .NET 10 consumer

Build JWCEssentials, CrystalCatalystLibrary and NewLib in that order.
Choose the smallest offering that covers your application. Each one
includes the preceding offering through its manifest.

| Offering | Consumer capabilities |
| --- | --- |
| [Lightning.V1](DotNet/Libs/Lightning.V1/Lightning.V1/Lightning.V1.cs_proj.json) | Collections, computation, threading and Tape, with no graphics dependencies |
| [NewLib](DotNet/Libs/NewLib/NewLib/NewLib.cs_proj.json) | Color, geometry, numerical utilities and image buffers |
| [NewLib_Crystal](DotNet/Libs/NewLib/NewLib_Crystal/NewLib_Crystal.cs_proj.json) | Skia adapters and the CrystalSkia offering |
| [GLInterop](DotNet/Libs/GLInterop/GLInterop/GLInterop.cs_proj.json) | The OpenGL layer and the CrystalOpenGL offering |

```bash
newage_csproj list --source --repo NewLib
newage_csproj show NewLib_Crystal --recursive
newage_csproj apply MyApp.csproj NewLib_Crystal --dry-run
newage_csproj apply MyApp.csproj NewLib_Crystal
```

Source discovery works before building. Applying NewLib_Crystal makes
both `NewLib.Numeric.Clamp(1.5)` and `new Lightning.V1.Tape("Demo")`
available directly. To use Crystal's OpenGL helpers without GLInterop,
run `newage_csproj apply MyApp.csproj NewLib_Crystal CrystalOpenGL`.

### Apply explicit files

From the NewLib repository root, choose **one** of these examples.
Lightning.V1 has no includes. The NewLib file now includes Lightning.V1
by name, so supply its directory as the catalog.

```bash
csproj_apply_manifest MyApp.csproj DotNet/Libs/Lightning.V1/Lightning.V1/Lightning.V1.cs_proj.json

csproj_apply_manifest MyApp.csproj DotNet/Libs/NewLib/NewLib/NewLib.cs_proj.json \
  --catalog DotNet/Libs/Lightning.V1/Lightning.V1
```

For the two graphics offerings, use the complete staged framework directory
printed by `newage_csproj path` as the catalog. The generated Lightning.V1
reference retains its conventional HintPath under `$(MyReferencePath)`.
Build with NewAge set or supply MyReferencePath to MSBuild.

Run `bash Tools/test_manifest_consumers.sh` in a configured workspace to
build four fresh console projects and compare source and staged application.
The OpenGL check runs without creating a window or a GL context. See
`JWCEssentials/docs/CSProj-Manifests.md` for the shared conventions.

## Assemblies

NewLib ships four assemblies. They form a dependency chain:

```
Lightning.V1           (no dependencies)
     │
 NewLib                (depends on Lightning.V1)
     │
 NewLib_Crystal        (depends on NewLib + SkiaSharp + CrystalCatalystLibrary)
     │
 GLInterop             (depends on NewLib + NewLib_Crystal + CrystalCatalystLibrary + Silk.NET.OpenGL)
```

### `Lightning.V1`

**Location:** `DotNet/Libs/Lightning.V1/`  
**Namespaces:** `Lightning` (including Modulo) and `Lightning.V1` (including Tape)
**No upstream dependencies.** A standalone low-level utility library.

Key areas:

| Area | Main types |
|---|---|
| Linked list with cursor navigation | `QuickList<T>`, `QuickDict<K,V>` |
| Stack collections | `LIFO<T>`, `ValueStack<T>` |
| Ring buffer | `CircularBuffer<T>` |
| Hash algorithms | `ElfHash`, `PJW_Hash`, `ElfHash_Table` |
| Tape / step-execution engine | `Tape<TContext>`, `Tape.IStep<T>`, `EnumeratorStep<T>` |
| Thread pool and batching | `_Threading.Manager`, `_Threading.Thread`, `_Threading.Batch`, `_Threading.BatchThread` |
| Synchronization primitives | `_Threading.Semaphore`, `_Threading.Barrier` |
| Stream abstractions | `IStream`, `IDataStream`, `StreamProxy`, `DataStreamProxy` |
| Serialization | `SerializeJsonMulti`, `SoftCall` (IL-based dynamic dispatch) |
| Signal processing | `Complex`, `Fourier` (FFT/DFT), `FIRFilter`, `Spline` |
| Random number generation | `Random_MT19937` (Mersenne Twister) |
| Utilities | `Types`, `Arg<A…Z>`, `FunctionStack`, `Differential`, `Modulo`, `StringCursor`, `Timer` |

The **Tape** system is the most distinctive Lightning design. A `Tape<TContext>` is an ordered sequence of `IStep` objects with a movable cursor. Each `Execute` call can advance or hold the cursor, push/pop steps, or hand control to a sub-tape. `EnumeratorStep` wraps a C# `IEnumerable<bool>` coroutine so a step can yield mid-computation without giving up its state. See `Lightning.Tests/TapeTests.cs` and `TapeCoroutineTests.cs` for usage patterns.

### `NewLib`

**Location:** `DotNet/Libs/NewLib/NewLib/`  
**Namespace:** `NewLib`  

Key areas:

| Area | Main types / files |
|---|---|
| 2D/3D vectors | `Pnt2D_i/l/f/d`, `Pnt3D_i/l/f/d`, `Vec2D_f/d`, `Vec3D_f/d` (`JWC_Vec.cs`) |
| 2D/3D matrices | `Mat2D_f/d` (3×3), `Mat3D_f/d` (4×4) (`JWC_Mat.cs`) |
| Geometry utilities | `GeoOps`, `Frustum`, `Camera` (stereo/mono, asymmetric frustum) |
| Pixel format structs | 32 generated pixel types: `rgba_b/s/f/d`, `bgra_b/s/f/d`, `rgb_*`, `bgr_*`, `argb_*`, `abgr_*`, `rgbla_*`, `lum_*`, `hsv` |
| Image buffer (Eisel) | `Eisel` (base), `BEisel` (byte), `SEisel` (short), `FEisel` (float), `DEisel` (double), `HSVEisel` |
| Color definitions | `Colors`, `HTMLColors` (147 named HTML colors) |
| Color model | `Palette`, `rgba_fixed`, `AlphaMode` |
| Paths and curves | `PathAdapter` (lines, circles, Bézier; nearest-point query, rasterization); [Skia path and font outline bridge](DotNet/Libs/NewLib/NewLib_Crystal/SkiaPathAdapter.md) |
| Signal processing | `Fir` (FIR filter, multiple window functions) |
| Math utilities | `Numeric` (clamp, lerp, PRNG, inverse factorial table), `Nth` (N-D linear interpolation), `Complex_f/d`, `Spline_Vec3D_d` |
| Code / text generation | `TabWriter`, `TreeWriter`, `CodeWriter` |
| Data I/O | `CSV_Parser` (IL-generated type parser), `PrimativeIO` (binary serialization) |
| Threading abstractions | `MultiThreading._Event`, `MultiThreading._Mutex` |
| Miscellaneous | `CRC64`, `AsciiBox`, `FPSMonitor`, `Utils`, `InheritableList<T>` |

**Pixel type naming convention:**  
Types follow the pattern `<channels>_<precision>` where channels ∈ {rgb, rgba, bgr, bgra, argb, abgr, rgbla, lum, hsv} and precision ∈ {b=byte, s=ushort, f=float, d=double}. All pixel types and their Eisel bindings are enumerated in `Pixels_NewLib`. The pixel struct source files under `Pixels/` are **generated** by the `BuildPixels` code-gen tool — edit the template, not the generated files.

**Eisel system:**  
An `Eisel` is a typed, 2-D image buffer backed by a managed `Array`. It provides GC-pinning leases (`PixelLease()` → `BitLease`) for safe interop with native code or OpenGL texture upload. Four concrete subclasses (`BEisel`, `SEisel`, `FEisel`, `DEisel`) correspond to the four precision tiers of `rgba` pixels. `Eisel.CreateEisel(width, height, type)` is the factory entry point.

### `NewLib_Crystal`

**Location:** `DotNet/Libs/NewLib/NewLib_Crystal/`  
**Namespace:** `NewLib_Skia`

The `NewLib_SK` class converts colors. `PixDataEisel` connects the Eisel image buffer to SkiaSharp.

- Create a live `SKBitmap` view over an Eisel's pinned memory.
- Obtain an `SKCanvas` for drawing into the buffer.
- Load/save images (PNG, JPEG) through Skia.
- Convert `Array` pixel data back to Eisel types.

Projects that do not need Skia can use `NewLib` alone.

### `GLInterop`

**Location:** `DotNet/Libs/GLInterop/`  
**Namespace:** `GLInterop`  

A modern OpenGL 3.3+ wrapper layered on top of [Silk.NET.OpenGL](https://github.com/dotnet/Silk.NET).

Key types:

| Type | Purpose |
|---|---|
| `GLInteropContext` | Thread-static holder for the active `Silk.NET.OpenGL.GL` instance. Call `GLInteropContext.Init(gl)` before using any other GLInterop type. |
| `GL` (static, in `GL.Silk.cs`) | Main entry point — thin typed wrappers over raw GL calls (draw, clear, viewport, shaders, uniforms, samplers, textures). |
| `Texture` | 2-D texture management. Accepts `Eisel`, `byte[]`, `IntPtr`, or any typed `Array`. Supports render-to-texture via `BeginRenderTo()`/`EndRenderTo()`. |
| `Texture3D` | 3-D texture management. Same upload/readback API as `Texture`. |
| `Sampler` | Wraps a GL sampler object; binds textures for shader use. |
| `Buffer<T>` | Wraps a GL buffer object (VBO); uploads data with `Data()`. |
| `VAO` | Wraps a vertex array object. |
| `IndexBuffer` | Wraps an element array buffer. |
| `Shader` / `Program` | Shader compilation and program linking; `ShaderFromPath()` loads GLSL from disk. |
| `Model` / `Model_BasicVertexIndexed` | Abstract model hierarchy. `Model_BasicVertexIndexed` manages a VAO+VBO+IBO and supports threaded normal computation via Lightning's `Batch` system. |
| `TextureQuad` | Screen-space quad renderer. `DrawUnproject()` unprojectors through a camera frustum for HUD overlays. |
| `e_` | ~7000-line GL enum definitions (GL 1.x through modern extensions). |
| `BasicVertex` | Vertex struct: position (`Vec3D_f`), normal (`Vec3D_f`), color (`rgba_d`), textel (`Pnt2D_d`). |

**C/Libs/JWC_GLStub** — this directory exists but contains no source files. It was a previous DllImport-based C stub that has been fully superseded by Silk.NET. The stub can be removed if its history is no longer needed.

---

## Platform support

All four assemblies target **net10.0** and compile on Linux and Windows.  
`GLInterop` requires an OpenGL 3.3-capable GPU and driver. The underlying `CrystalCatalystLibrary` handles platform windowing.

---

## Setup and build

### Prerequisites

- `$NewAge` environment variable set to the workspace root — see the [NewAge Developer Handbook](docs/NewAge_Handbook.md) for full workspace setup
- `JWCEssentials` and `CrystalCatalystLibrary` configured and built first

### Configure

```bash
./configure.sh              # from the NewLib repo root
# or explicitly:
./configure.sh --newage /path/to/Home.NewAge
```

### Build

**Via the workspace:**
```bash
newage_build_managed.sh NewLib Debug
```

**Per-solution (from the repository root):**
```bash
(cd DotNet/Libs/Lightning.V1 && dotnet build)
(cd DotNet/Libs/NewLib && dotnet build)
(cd DotNet/Libs/GLInterop && dotnet build)
```

**Build order matters:** Lightning.V1 must be staged before NewLib, and NewLib before GLInterop. The NewLib managed build hook orders these solutions. The workspace dependency sorter orders repositories.

### Running the demos

```bash
# Build first, then:
cd DotNet/Libs/NewLib/NewLibDemo
dotnet run

cd DotNet/Libs/GLInterop/testGLInterop
dotnet run

# GLInteropTemplate is a starter template — copy it to begin a new project:
cp -r DotNet/Libs/GLInterop/GLInteropTemplate MyNewProject
```

---

## Tests

From the NewLib root in a configured NewAge shell, use these commands for the Lightning.V1 xUnit suite. The test runner requires Python 3.9 or later.

```bash
newage_build_managed.sh NewLib Debug
./test-managed Debug
./test-managed --list --json
```

Managed tests use the binaries for the selected configuration. Add `--build` to build before running. `TestNewLib`, `TestNewLib_s`, and `testGLInterop` are manual visual demos.

For workspace-wide dispatch, JSON reports, and test registration, see the [NewAge testing guide](https://github.com/johnwaynecornell/JWCEssentials/blob/main/docs/NewAge-Testing.md). Existing workspaces can follow the [upgrade notice](NOTICE.20261209.TestInfrastructure.md) to refresh installed tools.

---

## Code generation

Two executables regenerate source files. Run them from the solution directory after modifying the inputs:

| Project | Input | Output | Trigger |
|---|---|---|---|
| `BuildPixels` | `pixel.template` | `NewLib/Pixels/*.cs` (32 files) | Edit the template |
| `BuildHTMLColors` | HTML color table (scraped via AngleSharp) | `NewLib/HTMLColors.cs` | Run to refresh the 147 named colors |

Do not hand-edit the generated files — changes will be overwritten.

---

## Maturity

| Assembly | Status |
|---|---|
| `Lightning.V1` | Active; xUnit tests cover Tape, QuickList, SoftCall; API stable |
| `NewLib` | Active; math and color types are production-quality; some utilities (e.g., `StdIO`, `CSV_Parser`) are early-stage |
| `NewLib_Crystal` | Thin bridge; stable as long as SkiaSharp API is stable |
| `GLInterop` | Actively developed; API is still evolving (HUD path in `TextureQuad` is new) |

The `C/Libs/JWC_GLStub` directory is a **dead end** — no source files remain. The CMake project for it is not wired into the workspace build.

---

## Design notes and known caveats

- **`Pnt` vs `Vec` distinction is intentional.** `Pnt` is a lightweight Cartesian coordinate value. `Vec` is the matrix-compatible homogeneous representation used by NewLib’s transformation pipeline. `Vec*` types carry `w` explicitly and are the correct input to `Mat2D`/`Mat3D` multiplication. This is documented in `JWC_Vec.cs`.
- **`Mat2D`/`Mat3D` use column-major field naming `_C_R`.** Documented in `JWC_Mat.cs`.
- **`Tape<TContext>` cursor behavior during `Remove()`.** When a step removes itself, the old node object survives the call; `Advance()` then follows the node's `next` link to the correct successor. The step object may cache a reference to its own list node via `CurrentThis` to enable this.
- **`SoftCall` uses `System.Reflection.Emit`.** Will not work in NativeAOT-published builds. Not a current concern but noted for future packaging decisions.
- **XML documentation for staged consumers.** Source comments are available when browsing the checkout. For IntelliSense on staged DLLs, enable XML documentation generation and distribute the matching XML files alongside the assemblies.

---

## License

MIT License. Copyright (c) 2024 John W. Cornell.

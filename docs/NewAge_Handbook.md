# NewAge Workspace — Developer Handbook

This document is the primary developer reference for the NewAge workspace. It covers workspace setup, the build system, repo conventions, the lane layout, and the registered repository family.

For the shared environment contract (environment variables, .NET SDK versions, native toolchain requirements) see [NewAgeEnvironment.md](NewAgeEnvironment.md).

---

## What NewAge is

The NewAge workspace is a **shared staging and dependency root** for a family of related repositories. Rather than putting everything in one repo or duplicating build infrastructure, each repo contributes its public surface to a central directory tree (`$NewAge`) that all other repos consume as a library path.

```
$NewAge/
  ├── JWCEssentials/          ← foundational C++ + Bash tooling + .NET bindings
  ├── JWCCommandSpawn/        ← cross-platform process spawning
  ├── CrystalCatalystLibrary/ ← windowing / rendering substrate
  ├── NewAge/                 ← top-level tools and workspace scripts
  ├── NewLib/                 ← .NET utility and rendering library family
  ├── bin/                    ← Bash tools (installed by configure.sh)
  ├── include/                ← public C++ headers (symlinked by configure.sh)
  ├── lib/                    ← staged native shared libraries
  └── DotNet/Libs/lib/        ← staged .NET assemblies
```

The workspace root is always exported as `$NewAge`. Every script and build file depends on it — if it is unset, tools fail fast with a clear error.

---

## Environment setup

### Setting `$NewAge`

```bash
export NewAge="$HOME/Home.NewAge"
```

Add this to your shell profile, or use `in_this_context.sh` (described below) for per-session configuration.

### Entering a configured context

`in_this_context.sh` at the workspace root sets `$NewAge`, updates `PATH` and `LD_LIBRARY_PATH` for a given build lane, and drops into a shell or runs a command:

```bash
./in_this_context.sh Debug -- bash                    # interactive shell for Debug lane
./in_this_context.sh Release -- bash                  # Release lane
./in_this_context.sh Debug clang -- bash              # specify toolchain
./in_this_context.sh Debug/Linux/x86_64/gcc -- bash   # fully qualified lane
```

All workspace `newage_*` scripts assume they are run after `$NewAge` is set, either from within a context shell or from a sourced shell profile.

---

## Bootstrap a fresh workspace

On a fresh machine, JWCEssentials must be cloned and configured first because it installs the Bash tooling that everything else depends on.

```bash
# 1. Clone JWCEssentials into the workspace root:
git clone https://github.com/johnwaynecornell/JWCEssentials "$NewAge/JWCEssentials"

# 2. Configure the workspace (installs Bash tools to $NewAge/bin):
"$NewAge/JWCEssentials/configure.sh"

# 3. Clone and build any other repo in one step via newage_go.sh:
"$NewAge/bin/newage_go.sh" "$NewAge" JWCCommandSpawn --build
"$NewAge/bin/newage_go.sh" "$NewAge" CrystalCatalystLibrary --build Release
```

`newage_go.sh` clones (if needed), runs `configure.sh`, and triggers the appropriate build — native, managed, or both.

---

## Workspace-level build commands

Once `JWCEssentials` is configured and its tools are in `$NewAge/bin`, the following commands are available:

### Configure

```bash
newage_all_configure.sh                  # configure every registered repo
```

Configure links each repo's public headers into `$NewAge/include/` and installs its Bash tools to `$NewAge/bin/`. It must be re-run after cloning a new repo.

### Build everything

```bash
newage_all_build_coordinated.sh Debug    # native + managed, Debug
newage_all_build_coordinated.sh Release  # Release
newage_all_build_coordinated.sh Both     # both configs in dependency order
```

### Build a single repo

```bash
newage_build_native.sh JWCEssentials Debug          # native (C++) only
newage_build_native.sh JWCCommandSpawn Release --fresh   # wipe CMake cache first
newage_build_managed.sh JWCEssentials Debug         # .NET only
newage_build_coordinated.sh CrystalCatalystLibrary Both --fresh --clean
```

Build flags:

| Flag | Effect |
|---|---|
| `Debug` / `Release` | Configuration |
| `Both` / `All` | Build both configurations |
| `--fresh` | Wipe the CMake cache before configuring |
| `--clean` | Run the build system's clean target first |

### Per-repo direct builds

Every repo also has its own front doors under `Dev/`:

```bash
# From inside a repo directory, with $NewAge set:
Dev/build_native.sh Debug
Dev/build_managed.sh Release --fresh
```

CMake directly (from repo root):

```bash
cmake -S . -B cmake-build-debug
cmake --build cmake-build-debug
```

.NET directly (from the project directory):

```bash
dotnet build
dotnet build -f net10.0
```

---

## Running tests

Native test executables are staged to the lane `bin/`:

```bash
./in_this_context.sh Debug -- test                   # JWCEssentials test binary
./in_this_context.sh Debug -- JWCCommandSpawn_test
./in_this_context.sh Debug -- test_bash_invoke
```

Or run directly from the CMake build directory without entering a context:

```bash
cmake-build-debug/test
cmake-build-debug/JWCCommandSpawn_test
```

---

## Packaging

`newage_collect.sh` assembles a self-contained, NewAge-shaped package from the workspace — useful for deploying to a machine that will only run (not build) the software:

```bash
newage_collect.sh "$NewAge" /tmp/MyPackage.NewAge Debug
newage_collect.sh --clone "$NewAge" /tmp/MyPackage.NewAge Debug Release
```

---

## Lane layout

Artifacts are staged by config and platform into a structured path called a **lane**:

```
$NewAge/
  bin/<Config>/<OS>/<Arch>/<Toolchain>/   ← executables
  lib/<Config>/<OS>/<Arch>/<Toolchain>/   ← shared libraries (.so / .dll)
  DotNet/Libs/lib/<Config>/<TargetFramework>/  ← .NET assemblies
  include/<RepoName>/                     ← public C++ headers
  bin/                                    ← Bash workspace tools
```

Example lane path: `Debug/Linux/x86_64/gcc`

When a test binary or application runs inside `./in_this_context.sh`, `PATH` and `LD_LIBRARY_PATH` are extended to include the lane, so native libraries resolve automatically.

.NET projects reference the staged assemblies through:
```
$NewAge/DotNet/Libs/lib/<Configuration>/<TargetFramework>
```
declared as `MyReferencePath` in `.csproj` files.

---

## CMake integration

All native repos include `JWCEssentials.cmake` from the workspace:

```cmake
include($ENV{NewAge}/include/JWCEssentials/JWCEssentials.cmake)
```

This module provides:

| Macro / function | What it does |
|---|---|
| `__EXPORT__` / `__IMPORT__` | Platform-correct `dllexport` / `dllimport` / visibility attributes |
| `newage_configure_native_paths(target)` | Sets CMake output directories to the lane staging paths |
| `shuttle(target bin\|lib)` | Post-build copy of the output into the correct lane directory |

---

## Dependency ordering

Each repo declares its upstream dependencies in `Dev/NewAgeDeps.lst` as a list of repo names. `newage_dep_sort.sh` reads these files and computes a topological build order. The workspace-level build scripts use this to ensure that upstream repos are always configured and built before their dependents.

`JWCEssentials` must always be first — it has no dependencies and provides the tooling everything else needs.

---

## Per-repo conventions

Every repo in the workspace follows the same layout:

| File / directory | Purpose |
|---|---|
| `configure.sh` | Links public headers into `$NewAge/include/`, installs tools to `$NewAge/bin/` |
| `CMakeLists.txt` | Native build entry point (C++17, includes `JWCEssentials.cmake`) |
| `Dev/build_native.sh` | Native build front door |
| `Dev/build_managed.sh` | Managed (.NET) build front door |
| `Dev/NewAgeDeps.lst` | Upstream repo dependencies for dep-sort |
| `Docket.md` | In-repo work tracking (`> Dokets:v1` format) |
| `CLAUDE.md` | Repo-specific guidance for Claude Code |

---

## Platform branching

Platform-specific native source lives under:

```
src/Platform_Linux/
src/Platform_Windows/
```

CMake selects the appropriate sources by `CMAKE_SYSTEM_NAME`. The lane path (`Linux` vs `Windows`) follows the same logic.

---

## Registered repositories

| Repo | Language | Description |
|---|---|---|
| `JWCEssentials` | C++17 / .NET | Foundational utilities, Bash workspace tooling, .NET bindings |
| `JWCCommandSpawn` | C++ | Cross-platform process spawning with full stdin/stdout/stderr control |
| `CrystalCatalystLibrary` | C++ / .NET | Cross-platform windowing, OpenGL context, Skia rendering substrate |
| `NewAge` | Bash / .NET / HTML | Top-level workspace tools, scripts, and miscellaneous projects |
| `NewLib` | .NET | Utility and rendering library family (see below) |

---

## NewLib

`NewLib` is a .NET library family that builds on top of `JWCEssentials` and `CrystalCatalystLibrary`. It ships four assemblies in dependency order:

```
Lightning.V1          (standalone — no workspace deps)
     │
  NewLib              (depends on Lightning.V1)
     │
  NewLib_Crystal      (adds SkiaSharp + CrystalCatalystLibrary bridge)
     │
  GLInterop           (adds Silk.NET OpenGL + full rendering layer)
```

| Assembly | Purpose |
|---|---|
| `Lightning.V1` | Low-level infrastructure: linked lists, Tape step engine, threading, FFT, Mersenne Twister, serialization |
| `NewLib` | Math (vectors, matrices, complex), pixel formats, Eisel image buffers, FIR filtering, code generation utilities |
| `NewLib_Crystal` | Bridges NewLib Eisel buffers to SkiaSharp for GPU-accelerated 2-D drawing |
| `GLInterop` | OpenGL 3.3 wrapper: textures, shaders, VAO/VBO/IBO, indexed models, HUD quads |

Discover these offerings with `newage_csproj list --source --repo NewLib`.
Preview a core project with `newage_csproj apply MyApp.csproj NewLib --dry-run`.
This includes Lightning.V1 automatically. For just the low-level utilities
use `newage_csproj apply MyApp.csproj Lightning.V1`. See the
[consumer guide](../README.md#configure-a-net-10-consumer) for explicit files and graphics offerings.

### Key concepts

**Eisel** — a typed, pinnable 2-D pixel buffer (`Eisel`, `BEisel`, `SEisel`, `FEisel`, `DEisel`). Always access memory through `PixelLease()` rather than pinning the array directly.

**Tape** — `Lightning.V1.Tape<TContext>` is a cursor-driven step-execution engine. Each `IStep.Execute` call returns `true` to advance the cursor or `false` to hold it. `EnumeratorStep` wraps a C# `IEnumerable<bool>` coroutine for stateful multi-turn steps.

**Pixel type names** — `<channels>_<precision>`: e.g. `rgba_b` (byte), `rgba_s` (ushort), `rgba_f` (float), `rgba_d` (double). Pixel source files under `NewLib/Pixels/` are generated — edit the template, not the output.

**Matrix field naming** — `Mat2D_*` (3×3) and `Mat3D_*` (4×4) use `_C_R` field names (column, row), column-major, matching OpenGL convention.

**`Pnt` vs `Vec`** — `Pnt*` types hold bare coordinates with no homogeneous `w`. `Vec*` types carry `w=1` for correct matrix multiplication and perspective divide. The distinction is intentional: a point in space has no inherent direction.

---

## See also

- [NewAgeEnvironment.md](docs/NewAgeEnvironment.md) — environment contract, SDK requirements, fresh-system verification
- `JWCEssentials/docs/` — C++ API documentation, Mercury arbitrary-precision library
- `NewLib/README.md` — full NewLib assembly and API reference
- `NewLib/CLAUDE.md` — NewLib-specific guidance for Claude Code

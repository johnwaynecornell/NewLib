# NewLib

NewLib is a high-performance .NET library for pixel manipulation, image buffering, and mathematical operations. It serves as a foundational component of the **NewAge** ecosystem, providing low-level abstractions for handling image data in a generic and extensible way.

## Overview

At its core, NewLib introduces the concept of an **Eisel**—a flexible image buffer that wraps multi-dimensional arrays of pixels. It supports a wide variety of pixel formats (RGB, RGBA, HSV, Luminance) across different data types (byte, short, float, double).

NewLib is designed for interoperability and performance, utilizing pinned memory leases for direct access to pixel data, making it suitable for integration with native libraries and high-performance graphics frameworks.

## Relationship to NewAge and JWCEssentials

- **NewAge**: The broader workspace and ecosystem where NewLib is used for advanced graphics and image processing applications.
- **JWCEssentials**: A sibling library providing core utilities that NewLib may depend on or complement.
- **NewLib_Crystal**: An integration layer (located in this repository) that bridges NewLib with SkiaSharp and the CrystalCatalyst library, including the [RGBA parameter editor and named colors](NewLib_Crystal/ColorParameterEditors.md).

See [Skia PathAdapter interoperability and artistic field rendering](NewLib_Crystal/SkiaPathAdapter.md) for vector and font outline examples.

## Key Features

- **Generic Pixel Buffers (Eisel)**: Abstract representation of images with built-in memory management and locking.
- **Rich Pixel Type System**: Specialized structs for numerous color models and bit depths.
- **Math & Geometry**: Support for complex numbers, matrices (`JWC_Mat`), vectors (`JWC_Vec`), and geometric primitives (`Rect`, `Pnt`, `Sz`).
- **SkiaSharp Integration**: Seamless conversion between `Eisel` buffers and SkiaSharp `SKBitmap` or `SKCanvas`.

## Supported Platforms

- **Runtime**: .NET 10.0+
- **Platforms**: Linux, Windows, macOS (via SkiaSharp native assets).

## Setup & Build

NewLib uses a standard .NET build system with a custom staging process.

```bash
dotnet build NewLib.sln
```

*Note: The build process includes a post-build event that runs `NewAge_stage.sh` to organize output binaries for the NewAge ecosystem.*

## Maturity

NewLib is a mature core library used extensively within the NewAge workspace. While it is stable for its intended use cases, it is undergoing continuous documentation improvements to clarify public API contracts.

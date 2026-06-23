// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

namespace GLInterop;

/// <summary>
/// Holds the active Silk.NET OpenGL instance for the current thread.
///
/// GL contexts are thread-affine. After making your context current on a thread,
/// call <see cref="Init"/> once. All GLInterop texture operations will then
/// route through CrystalOpenGL
/// </summary>
public static class GLInteropContext
{
    // Fully-qualified to avoid collision with the GLInterop.GL P/Invoke class.
    [ThreadStatic]
    private static Silk.NET.OpenGL.GL? _gl;

    /// <summary>Sets the active GL for this thread. Call once after making the context current.</summary>
    public static void Init(Silk.NET.OpenGL.GL gl)
        => _gl = gl ?? throw new ArgumentNullException(nameof(gl));

    /// <summary>Returns the active GL for this thread, or throws if <see cref="Init"/> has not been called.</summary>
    public static Silk.NET.OpenGL.GL SilkGL
        => _gl ?? throw new InvalidOperationException(
               "GLInteropContext.Init(gl) has not been called on this thread. " +
               "Call Init after making the OpenGL context current.");

    /// <summary>True if a GL instance has been installed on this thread.</summary>
    public static bool IsInitialized => _gl != null;
}

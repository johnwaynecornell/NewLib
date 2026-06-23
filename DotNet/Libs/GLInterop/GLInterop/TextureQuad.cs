// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System.Collections.Generic;
using System.Runtime.InteropServices;
using NewLib;
using CrystalOpenGL;
using SilkGL = Silk.NET.OpenGL.GL;

namespace GLInterop;

/// <summary>
/// Renders a <see cref="Texture"/> as a screen-space quad by unprojecting pixel coordinates
/// through the camera frustum.
///
/// Usage pattern (view-space approach — same as Sceen2 in the demo):
///   1. Call <see cref="DrawUnproject"/> after setting projectionMatrix on the program.
///   2. The quad is placed at view-space depth <c>viewZ</c> and pixel-aligned to the viewport.
///   3. modelViewMatrix is set to Identity internally (geometry comes back from _Unproject
///      already in view space).
/// </summary>
public static class TextureQuad
{
    // VAO + VBO per program handle so attribute layout is correctly bound once.
    private static readonly Dictionary<uint, (VAO vao, Buffer buf)> _cache = new();

    /// <summary>
    /// Draws <paramref name="texture"/> as a rectangle aligned to screen pixel coordinates.
    /// </summary>
    /// <param name="texture">Texture to display.</param>
    /// <param name="camera">Camera whose <c>CurrentFrustum</c> is used for unprojection.</param>
    /// <param name="program">Active shader program; must have projectionMatrix already set.</param>
    /// <param name="screenX">Left pixel of the quad (0 = left edge of viewport).</param>
    /// <param name="screenY">Top pixel of the quad (0 = top edge of viewport).</param>
    /// <param name="screenW">Width in pixels.</param>
    /// <param name="screenH">Height in pixels.</param>
    /// <param name="viewZ">View-space Z depth (negative — e.g. -50.0 places it in front of the camera).</param>
    /// <param name="viewport">Viewport rectangle giving pixel dimensions for the coordinate system.</param>
    public static void DrawUnproject(
        Texture texture,
        Camera camera,
        Program program,
        int screenX,
        int screenY,
        int screenW,
        int screenH,
        double viewZ,
        Rectangle viewport)
    {
        if (!_cache.TryGetValue(program.Handle, out var pair))
        {
            var vao = new VAO();
            var buf = Element.GetBuffer(program, vao, typeof(BasicVertex));
            pair = (vao, buf);
            _cache[program.Handle] = pair;
        }

        var frustum = camera.CurrentFrustum;

        // Unproject pixel corners → view space.
        Vec3D_d tl = frustum._Unproject(new Vec3D_d(screenX, screenY, viewZ, -viewZ), viewport);
        Vec3D_d tr = frustum._Unproject(new Vec3D_d(screenX + screenW, screenY, viewZ, -viewZ), viewport);
        Vec3D_d bl = frustum._Unproject(new Vec3D_d(screenX, screenY + screenH, viewZ, -viewZ), viewport);
        Vec3D_d br = frustum._Unproject(new Vec3D_d(screenX + screenW, screenY + screenH, viewZ, -viewZ), viewport);

        // Two counter-clockwise triangles forming the quad.
        var verts = new BasicVertex[6];
        verts[0] = MakeVert(tl, 0, 0);
        verts[1] = MakeVert(tr, 1, 0);
        verts[2] = MakeVert(bl, 0, 1);
        verts[3] = MakeVert(tr, 1, 0);
        verts[4] = MakeVert(br, 1, 1);
        verts[5] = MakeVert(bl, 0, 1);

        // Identity model-view: view-space coords pass straight through.
        Mat3D_d identity = Mat3D_d.Identity;
        program.Use();
        GL.LoadMatrix(program.Handle, "modelViewMatrix", ref identity);

        SilkGL? silk = GLInteropContext.IsInitialized ? GLInteropContext.SilkGL : null;

        int prevActiveTexEnum = GLHelper.GetInteger(silk, Silk.NET.OpenGL.GetPName.ActiveTexture);

        texture.Sampler.Bind(texture);
        texture.Sampler.SamplerUniform(program, "gSampler");

        silk.Enable(Silk.NET.OpenGL.EnableCap.Blend);
        silk.BlendFunc(Silk.NET.OpenGL.BlendingFactor.SrcAlpha,
            Silk.NET.OpenGL.BlendingFactor.OneMinusSrcAlpha);
        silk.DepthMask(false);

        pair.buf.Bind();
        pair.buf.Data(verts, Marshal.SizeOf<BasicVertex>() * 6);
        pair.vao.Bind();
        GL.DrawArrays(0, 6);

        silk.Disable(Silk.NET.OpenGL.EnableCap.Blend);
        silk.DepthMask(true);

        // Restore the active texture unit so the JWC_GLStub state machine is undisturbed.
        silk.ActiveTexture((Silk.NET.OpenGL.TextureUnit)prevActiveTexEnum);
    }

    private static BasicVertex MakeVert(Vec3D_d pos, double u, double v)
    {
        Pnt3D_d n = new Pnt3D_d();
        n.x = 0; n.y = 0; n.z = 1;    // facing the camera in view space

        var vert = new BasicVertex();
        vert.Position = pos;
        vert.Normal   = n;
        vert.Color    = new rgba_d(1, 1, 1, 1);
        vert.Textel   = new Pnt2D_d(u, v);
        return vert;
    }
}

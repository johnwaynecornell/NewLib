// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using GLInterop;
using NewLib;
using CrystalCatalystLibrary.net;
using CrystalOpenGL;
using Application = CrystalCatalystLibrary.net.Application;

public partial class MainWindow
{
    public CrystalWindow wnd;
    public Silk.NET.OpenGL.GL _gl = null!;
    private bool _initialized = false;

    public MainWindow()
    {
        wnd = CrystalWindow.Create(800, 600, "GLInterop Template");
        wnd.OnDraw = OnDraw;
        wnd.OnClose = OnClose;
        wnd.OnIdle = OnIdle;
        wnd.ApplicationRetain();

        // Initialize OpenGL 3.3
        if (!wnd.GLInitVersioned(3, 3))
        {
            Console.WriteLine("Failed to initialize OpenGL 3.3");
            return;
        }

        _gl = Silk.NET.OpenGL.GL.GetApi(wnd.GLGetProcAddress);

        // Mandatory initialization for GLInterop
        GLInteropContext.Init(_gl);
    }

    private void OnIdle(CrystalWindow windowHandle)
    {
        if (!_initialized) return;
        wnd.QueueRedraw();
    }

    private void OnClose(CrystalWindow windowHandle)
    {
        wnd.ApplicationRelease();
    }

    private void DoInit()
    {
        if (_initialized) return;
        _initialized = true;
        // Add your initialization logic here (shaders, textures, buffers)
        
        //fragShader = Shader.ShaderFromPath (Path.Combine(NewLib.Utils.CallerPath, "Fragment.Shader"), false);
        //vertShader = Shader.ShaderFromPath (Path.Combine(NewLib.Utils.CallerPath, "Vertex.Shader"), true);

        Console.WriteLine("GLInterop Template Initialized");
    }

    private void OnDraw(CrystalWindow windowHandle)
    {
        wnd.GLMakeCurrent();

        if (!_initialized)
            DoInit();

        // Clear screen
        rgba_d clearColor = new rgba_d(0.1, 0.2, 0.3, 1.0);
        int w, h;
        wnd.GetSize(out w, out h);
        GLInterop.GL.Viewport(0, 0, w, h);
        GLInterop.GL.ClearVars(ref clearColor, 1.0f);

        // Add your drawing logic here

        wnd.GLPresent();
    }
}

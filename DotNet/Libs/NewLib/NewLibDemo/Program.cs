using System;
using NewLib;
using NewLib_Skia;
using SkiaSharp;

namespace NewLibDemo;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        Console.WriteLine("=== NewLib Demonstration ===");
        
        DemoMath();
        DemoCodeGen();
        DemoTextArt();
        DemoImage();
        
        Console.WriteLine("\nDemo completed.");
    }

    static void DemoImage()
    {
        Console.WriteLine("\n--- Image Demo (PixDataEisel) ---");
        Console.WriteLine("Note: Image loading requires an image file (e.g., Lion.jpg).");
        // Example usage:
        // var eisel = PixDataEisel.LoadFromFile<BEisel>("Lion.jpg");
        // Console.WriteLine($"Loaded image: {eisel.Width}x{eisel.Height}");
    }

    static void DemoMath()
    {
        Console.WriteLine("\n--- Math Demo (Matrices & Vectors) ---");
        
        Mat3D_d identity = Mat3D_d.Identity;
        Console.WriteLine($"Identity Matrix (ToString): {identity}");
        Console.WriteLine($"Identity Matrix (RowMajor): {identity.ToStringRowMajor()}");
        Console.WriteLine($"Identity Matrix (ColumnMajor): {identity.ToStringColumnMajor()}");
        
        double th = Math.PI / 4; // 45 degrees
        Mat3D_d rotation = Mat3D_d.rotate_xy(th);
        Console.WriteLine($"Rotation XY (45 deg) RowMajor: {rotation.ToStringRowMajor()}");
        
        Vec3D_d v = new Vec3D_d(1, 0, 0, 1);
        Vec3D_d rotatedV = rotation * v;
        Console.WriteLine($"Vector {v} rotated to {rotatedV}");
        
        Mat3D_d inverse = rotation.Inverse();
        Mat3D_d result = rotation * inverse;
        Console.WriteLine("Rotation * Inverse (should be Identity):");
        Console.WriteLine(result.ToStringRowMajor());

        Console.WriteLine("\n--- 2D Matrix Demo ---");
        Mat2D_f m2 = Mat2D_f.translate(10, 20);
        Console.WriteLine($"2D Translate (10, 20) RowMajor: {m2.ToStringRowMajor()}");
        Console.WriteLine($"2D Translate (10, 20) ColumnMajor: {m2.ToStringColumnMajor()}");
    }

    static void DemoCodeGen()
    {
        Console.WriteLine("\n--- Code Generation Demo (CodeWriter & TreeWriter) ---");
        
        CodeWriter cw = new CodeWriter();
        cw.WriteLine("public class HelloWorld");
        cw.scope_in();
        cw.WriteLine("public void SayHello()");
        cw.scope_in();
        cw.WriteLine("Console.WriteLine(\"Hello from CodeWriter!\");");
        cw.scope_out();
        cw.scope_out();
        
        Console.WriteLine("Generated Code:");
        Console.WriteLine(cw.FinalString());

        Console.WriteLine("TreeWriter Output:");
        TreeWriter tw = new TreeWriter();
        tw.scope_in();
        tw.WriteLine("Root");
        tw.scope_in();
        tw.WriteLine("Child A");
        tw.WriteLine("Child B");
        tw.scope_in();
        tw.WriteLine("Grandchild B1");
        tw.scope_out();
        tw.scope_out();
        tw.scope_out();
        Console.WriteLine(tw.FinalString());
    }

    static void DemoTextArt()
    {
        Console.WriteLine("\n--- Text Art Demo (AsciiBox) ---");
        
        // Simple 5x5 box demo
        for (int y = 0; y < 5; y++)
        {
            for (int x = 0; x < 5; x++)
            {
                int dx = (x == 0) ? -1 : (x == 4 ? 1 : 0);
                int dy = (y == 0) ? -1 : (y == 4 ? 1 : 0);
                char c = AsciiBox.self.GetAt(0, 0, dx, dy);
                Console.Write(c == 0 ? ' ' : c);
            }
            Console.WriteLine();
        }
    }
}

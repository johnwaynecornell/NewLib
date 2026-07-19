// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
/// <summary>
/// Provides a collection of mathematical utilities and constants used throughout NewLib.
/// Includes support for clamping, interpolation, and specialized math functions.
/// </summary>
public class Numeric
{
    /// <summary>
    /// Thread-local random number generator.
    /// </summary>
    [ThreadStatic]
    public static Random _rand;

    /// <summary>
    /// Gets a thread-safe <see cref="Random"/> instance.
    /// </summary>
    public static Random rand
    {
        get
        {
            if (_rand == null)
                _rand = new Random ();
            return _rand;
        }
    }

    /// <summary>
    /// The size of the pre-computed inverse factorial table.
    /// </summary>
    public const int InverseFactorialTableSize = 8192;

    /// <summary>
    /// A pre-computed table of inverse factorials (1/n!).
    /// </summary>
    public static double[] InverseFactorialTable = InitInverseFactorialTable();

    /// <summary>
    /// Initializes the inverse factorial table.
    /// </summary>
    /// <returns>An array containing inverse factorial values.</returns>
    public static double[] InitInverseFactorialTable()
    {
        double[] r = new double[InverseFactorialTableSize];
        double v = 1.0;

        for (int i = 1; i < InverseFactorialTableSize; i++)
        {
            v /= i;
            r[i] = v;
        }

        return r;
    }

    /// <summary>
    /// Performs a bitwise left rotation on a 32-bit integer.
    /// </summary>
    /// <param name="a">The value to rotate.</param>
    /// <param name="shift">The number of bits to shift.</param>
    /// <returns>The rotated value.</returns>
    public static int rol(int a, int shift)
    {
        uint A = (uint)a;

        shift %= 32;

        return (int)((A << shift) + (A >> (32 - shift)));

    }


    /// <summary>
    /// Clamps a double value between 0 and 1.
    /// </summary>
    /// <param name="i">The value to clamp.</param>
    /// <returns>A value between 0 and 1.</returns>
    public static double Clamp(double i)
    {
        if (i < 0)
            return 0;
        if (i > 1)
            return 1;

        return i;
    }

    /// <summary>
    /// Clamps a double value between -1 and 1.
    /// </summary>
    /// <param name="i">The value to clamp.</param>
    /// <returns>A value between -1 and 1.</returns>
    public static double NormClamp(double i)
    {
        if (i < -1)
            return -1;
        if (i > 1)
            return 1;

        return i;
    }

    /// <summary>
    /// Clamps a float value between 0 and 1.
    /// </summary>
    /// <param name="i">The value to clamp.</param>
    /// <returns>A value between 0 and 1.</returns>
    public static float Clamp(float i)
    {
        if (i < 0)
            return 0;
        if (i > 1)
            return 1;

        return i;
    }

    /// <summary>
    /// Clamps a float value between -1 and 1.
    /// </summary>
    /// <param name="i">The value to clamp.</param>
    /// <returns>A value between -1 and 1.</returns>
    public static float NormClamp(float i)
    {
        if (i < -1)
            return -1;
        if (i > 1)
            return 1;

        return i;
    }


    /// <summary>
    /// Calculates the sine of (i * PI / 2).
    /// </summary>
    /// <param name="i">The input value.</param>
    /// <returns>The result of the sine calculation.</returns>
    public static double SinI(double i)
    {
        return Math.Sin (i * Math.PI / 2);
    }

    /// <summary>
    /// Linearly interpolates between two values.
    /// </summary>
    /// <param name="a">The start value.</param>
    /// <param name="b">The end value.</param>
    /// <param name="x">The interpolation factor (typically 0 to 1).</param>
    /// <returns>The interpolated value.</returns>
    public static double Interpolate(double a, double b, double x)
    {
        return (a + (b - a) * x);
    }

    /// <summary>
    /// Generates a random double in the range [-1, 1).
    /// </summary>
    /// <returns>A random value between -1 and 1.</returns>
    public static double RandNorm()
    {
        return (rand.NextDouble () - .5) * 2.0;
    }
    
    /// <summary>
    /// Calculates the floating-point remainder of a/b, ensuring the result is positive.
    /// </summary>
    /// <param name="a">The dividend.</param>
    /// <param name="b">The divisor.</param>
    /// <returns>The remainder.</returns>
    public static double fmod(double a, double b)
    {
        double q = a / b;

        q -= Math.Truncate(q);
        if (q < 0) q += 1;
        
        return q * b;
    }


	} 

}


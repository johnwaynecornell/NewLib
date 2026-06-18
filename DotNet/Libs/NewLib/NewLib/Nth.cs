// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
//using System;

namespace NewLib
{
    public class Nth
    {
        public delegate T SampleDelegate<T>(System.Array inputArray, int[] coords);
        public static T SampleDefault<T>(Array inputArray, int[] coords)
        {
            return (T)inputArray.GetValue(coords);
        }
        
        public delegate T InterpolateDelegate<T>(T a, T b, double q);
        public static double InterpolateDouble(double a, double b, double q)
        {
            return a + (b - a) * q;
        }

        //if you like param arrays here is a nice convenience wrapper
        public static T Interpolate<T>(System.Array inputArray, int[] coords, InterpolateDelegate<T> interpol,
            bool half = false, SampleDelegate<T>? sample = null)
        {
            double[] newCoords = new double[coords.Length];
            for (int i=0; i<coords.Length; i++)
            {
                newCoords[i] = coords[i];
            }
            
            return Interpolate(inputArray, newCoords, interpol, half, sample);
        }

        public static T Interpolate_HalfUnit<T>(System.Array inputArray, int[] coords, InterpolateDelegate<T> interpol,
            SampleDelegate<T>? sample = null)
        {
            return Interpolate(inputArray, coords, interpol, true, sample);
        }
        
        public static T Interpolate<T>(System.Array inputArray, double[] coords, InterpolateDelegate<T> interpol, bool half = false, SampleDelegate<T>? sample = null)
        {
            int dimension;
            int numDimensions = coords.Length;

            if (inputArray.Rank != numDimensions)
                throw new System.ArgumentException("inputArray and coords must have the same number of dimensions");
            
            if (sample == null) 
                sample = SampleDefault<T>;
            
            int stackHeight = 1 << numDimensions;
            
            T[] flat = new T[stackHeight];

            int[] baseCoords = new int[numDimensions];
            int[] interpCoords = new int[numDimensions];
            
            double[] _q = new double[numDimensions];
            if (!half)
            {
                for (dimension = 0; dimension < numDimensions; dimension++)
                {
                    baseCoords[dimension] = (int)Math.Floor(coords[dimension]);
                    _q[dimension] = coords[dimension] - baseCoords[dimension];
                }
            }
            else
            {
                for (dimension = 0; dimension < numDimensions; dimension++)
                {
                    double shifted = coords[dimension] + 0.5;
                    if (shifted >= inputArray.GetLength(dimension))
                        shifted = inputArray.GetLength(dimension) - 1;

                    baseCoords[dimension] = (int) Math.Floor(shifted);
                    _q[dimension] = shifted - baseCoords[dimension];
                }
            }
            
            for (int i = 0; i < stackHeight; i++)
            {
                int ii = i;
                
                for (dimension = 0; dimension < numDimensions; dimension++)
                {
                    int p =  baseCoords[dimension] + (ii % 2);
                    if (p >= inputArray.GetLength(dimension)) p = inputArray.GetLength(dimension) - 1;

                    interpCoords[dimension] = p;

                    ii >>= 1;
                }

                flat[i] = (T) sample(inputArray, interpCoords);
            }

            int foldedStackHeight = stackHeight;
            int dim = numDimensions-1;

            while (foldedStackHeight != 1)
            {
                foldedStackHeight >>= 1;
                for (int position = 0; position < foldedStackHeight; position++)
                {
                    flat[position] = interpol(flat[position], flat[position + foldedStackHeight], _q[dim]);
                    flat[position + foldedStackHeight] = default(T);
                }

                dim--;
            }

            return flat[0];
        }
    }
}
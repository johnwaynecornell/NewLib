// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
namespace NewLib
{
    public struct Pnt3D_dVolume
    {
        public Pnt3D_d Min;
        public Pnt3D_d Max;

        public Pnt3D_dVolume(Pnt3D_d Min, Pnt3D_d Max)
        {
            this.Min = Min;
            this.Max = Max;
        }

        public bool contains(Pnt3D_d pnt)
        {
            if (pnt.x > Max.x || pnt.x < Min.x) return false;
            if (pnt.y > Max.y || pnt.y < Min.y) return false;
            if (pnt.z > Max.z || pnt.z < Min.z) return false;

            return true;
        }

        public Pnt3D_dVolume contain(Pnt3D_d pnt)
        {
            Pnt3D_d Min = this.Min;
            Pnt3D_d Max = this.Max;

            if (pnt.x < Min.x) Min.x = pnt.x;
            if (pnt.y < Min.y) Min.y = pnt.y;
            if (pnt.z < Min.z) Min.z = pnt.z;

            if (pnt.x > Max.x) Max.x = pnt.x;
            if (pnt.y > Max.y) Max.y = pnt.y;
            if (pnt.z > Max.z) Max.z = pnt.z;

            return new Pnt3D_dVolume(Min, Max);
        }

        public Pnt3D_dVolume inflate(Pnt3D_d pnt)
        {
            return new Pnt3D_dVolume(Min-pnt, Max+pnt);
        }

        public Pnt3D_dVolume inflate(double d)
        {
            return inflate(new Pnt3D_d(d,d,d));
        }

        public Pnt3D_dVolume contain(Pnt3D_dVolume vol)
        {
            Pnt3D_d Min = this.Min;
            Pnt3D_d Max = this.Max;

            if (vol.Min.x < Min.x) Min.x = vol.Min.x;
            if (vol.Min.y < Min.y) Min.y = vol.Min.y;
            if (vol.Min.z < Min.z) Min.z = vol.Min.z;

            if (vol.Min.x > Max.x) Max.x = vol.Min.x;
            if (vol.Min.y > Max.y) Max.y = vol.Min.y;
            if (vol.Min.z > Max.z) Max.z = vol.Min.z;

            if (vol.Max.x < Min.x) Min.x = vol.Max.x;
            if (vol.Max.y < Min.y) Min.y = vol.Max.y;
            if (vol.Max.z < Min.z) Min.z = vol.Max.z;

            if (vol.Max.x > Max.x) Max.x = vol.Max.x;
            if (vol.Max.y > Max.y) Max.y = vol.Max.y;
            if (vol.Max.z > Max.z) Max.z = vol.Max.z;

            return new Pnt3D_dVolume(Min, Max);
        }
        
        public static Pnt3D_dVolume Infinity = new Pnt3D_dVolume(
            new Pnt3D_d(double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity),
            new Pnt3D_d(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity));

        public static Pnt3D_dVolume Infinity_Inv = new Pnt3D_dVolume(
            new Pnt3D_d(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity),
            new Pnt3D_d(double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity));
    }

}
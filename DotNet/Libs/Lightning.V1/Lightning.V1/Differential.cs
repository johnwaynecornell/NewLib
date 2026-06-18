// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
namespace Lightning
{
    public class Differential
    {
        public int a;
        int ap;

        public int b;
        int bp;

        int A1, B1;
        int A2, B2;

        public Differential(int A1, int A2, int B1, int B2)
        {
            this.A1 = A1;
            this.A2 = A2;
            this.B1 = B1;
            this.B2 = B2;
            this.DominantSelect = ' ';
            Reset();
        }

        public Differential(int A1, int A2, int B1, int B2, char Dominant)
        {
            this.A1 = A1;
            this.A2 = A2;
            this.B1 = B1;
            this.B2 = B2;
            this.DominantSelect = Dominant;
            Reset();
        }

        private char DominantSelect;


        public int i;
        public int I;

        char Dominant;

        int Numerator;
        int Denominator;

        int _Step;

        public void Reset()
        {
            int AD = A2 - A1;
            int BD = B2 - B1;

            if (AD < 0)
            {
                ap = -1;
                AD = -AD;
            }
            else
            {
                ap = 1;
            }

            if (BD < 0)
            {
                bp = -1;
                BD = -BD;
            }
            else
            {
                bp = 1;
            }

            a = A1;
            b = B1;

            i = 0;

            Numerator = 0;

            if (DominantSelect == ' ')
            {
                Dominant = AD >= BD ? 'A' : 'B';
            }
            else Dominant = DominantSelect;

            if (Dominant == 'A')
            {
                I = AD;
                Denominator = AD;
                _Step = BD;
            }
            else
            {
                I = BD;
                Denominator = BD;
                _Step = AD;
            }
        }

        public static bool operator true(Differential d)
        {
            return d.i <= d.I;
        }


        public static bool operator false(Differential d)
        {
            return d.i > d.I;
        }


        public static Differential operator ++(Differential d)
        {
            d.Step();
            return d;
        }

        public void Step()
        {
            if (Dominant == 'A')
            {
                a += ap;
                Numerator += _Step;
                while (Numerator >= Denominator && Denominator != 0)
                {
                    b += bp;
                    Numerator -= Denominator;
                }
            }
            else if (Dominant == 'B')
            {
                b += bp;
                Numerator += _Step;

                while (Numerator >= Denominator && Denominator != 0)
                {
                    a += ap;
                    Numerator -= Denominator;
                }

            }

            i++;
        }
    }
}
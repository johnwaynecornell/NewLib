// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    public class F<X>
    {
        public ReturnDelegate<X> Value;

        public F(ReturnDelegate<X> Value)
        {
            this.Value = Value;
        }

        public static implicit operator X(F<X> Input)
        {
            return Input.Value();
        }

        public static F<X> From(ReturnDelegate<X> Value)
        {
            return new F<X>(Value);
        }

        public static implicit operator F<X>(X Value)
        {
            return new F<X>(() => Value);
        }
    }

    public class F<X, Y>
    {
        public BasicDelegate<X, Y> Value;

        public F(BasicDelegate<X, Y> Value)
        {
            this.Value = Value;
        }

        public static F<X, Y> From(BasicDelegate<X, Y> Value)
        {
            return new F<X, Y>(Value);
        }
    }
}

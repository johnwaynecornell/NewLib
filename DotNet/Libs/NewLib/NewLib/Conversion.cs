// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using Lightning;

namespace NewLib
{
    public class Conversion<TA,TB>
    {
        public BasicDelegate<TA, TB> To;
        public BasicDelegate<TB, TA> From;

        public Conversion()
        {
            To = null;
            From = null;
        }

        public Conversion(BasicDelegate<TA, TB> to, BasicDelegate<TB, TA> from)
        {
            this.To = to;
            this.From = from;
        }
    }
}
// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    public class HexHash<T>
    {
        public HexHash<T>?[] Path = new HexHash<T>[16];

        public T Value = default!;

        public HexHash<T> Index(int[] Path)
        {
            HexHash<T> Current = this;            

            for (int i = 0; i < Path.Length; i++)
            {
                int Key = Path[i];

                if (Current.Path[Key] == null) Current.Path[Key] = new HexHash<T>();
                Current = Current.Path[Key]!;
            }

            return Current;
        }

        public T this[int[] Path]
        {
            get
            {
                HexHash<T> Current = this;

                for (int i = 0; i < Path.Length; i++)
                {
                    int Key = Path[i];
                    Current = Current.Path[Key]!;
                }

                return Current.Value;
            }

            set
            {
                Index(Path).Value = value;
            }
        }
    }
}

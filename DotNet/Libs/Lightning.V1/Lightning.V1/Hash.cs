// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace Lightning
{
    public abstract class Hash
    {
        public abstract ulong hash(ulong code, byte dta);

        public virtual ulong hash(ulong code, char v)
        {
            //code = hash(code, (byte)'C');
            return hash(code, (ushort) v);
        }

        public virtual ulong hash(ulong code, bool v)
        {
            //code = hash(code, (byte)'B');
            return hash(code, v ? 0xFF : 0x00);
        }

        
        public virtual ulong hash(ulong code, ushort v)
        {
            //code = hash(code, (byte)'S');
            return hash(hash(code, (byte) v), (byte)(v>>8));
        }

        public virtual ulong hash(ulong code, short v)
        {
            return hash(code, (ushort) v);
        }
        
        public virtual ulong hash(ulong code, uint v)
        {
            //code = hash(code, (byte)'U');
            return hash(hash(hash(hash(code, (byte) v), (byte) (v >> 8)), (byte) (v >> 16)), (byte) (v >> 24));
        }

        public virtual ulong hash(ulong code, ulong v)
        {
            //code = hash(code, (byte)'L');

            for (int i = 0; i < 8; i++)
            {
                code = hash(code, (byte) v);
                v >>= 8;
            }

            return code;
        }

        public virtual ulong hash(ulong code, float v)
        {
            //code = hash(code, (byte)'f');
            return hash(code, (ulong) BitConverter.DoubleToInt64Bits(v));
        }

        public virtual ulong hash(ulong code, double v)
        {
            //code = hash(code, (byte)'d');
            return hash(code, (ulong) BitConverter.DoubleToInt64Bits(v));
        }

        public virtual ulong hash(ulong code, sbyte v)
        {
            //code = hash(code, (byte)'b');
            return hash(code, (byte) v);
        }

        public virtual ulong hash(ulong code, int v)
        {
            //code = hash(code, (byte)'i');
            return hash(code, (uint) v);
        }
        
        public virtual ulong hash(ulong code, long v)
        {
            //code = hash(code, (byte)'l');
            return hash(code, (uint) v);
        }

        public virtual ulong hash(ulong code, String? S)
        {
            if (ReferenceEquals(S, null))
            {
                return hash(code, (Object?) null);
            }
            else
            {
                int l = S.Length;
                //code = hash(code, (byte)'s');
                code = hash(code, S.Length);
                for (int i = 0; i < l; i++) code = hash(code, S[i]);
                code = hash(code, (byte) 0);
            }

            return code;
        }
        
        public virtual ulong hash(ulong code, object? o)
        {
            if (o == null) return hash(code, (ulong) 0);
            if (o is bool) return hash(code, (bool) o);

            if (o is byte) return hash(code, (byte) o);
            if (o is sbyte) return hash(code, (sbyte) o);

            if (o is ushort) return hash(code, (ushort) o);
            if (o is short) return hash(code, (short) o);
            
            if (o is uint) return hash(code, (uint) o);
            if (o is int) return hash(code, (int) o);

            if (o is ulong) return hash(code, (ulong) o);
            if (o is long) return hash(code, (long) o);

            if (o is double) return hash(code, (double) o);
            if (o is float) return hash(code, (float) o);

            if (o is string) return hash(code, (string) o);

            if (o is IHasHash) return ((IHasHash)o).DoHash(this, code);

            throw new NotSupportedException("hasher does not know how to handle " + o.GetType().FullName);
        }
        
        
    }

    public interface IHasHash
    {
        ulong DoHash(Hash hasher, ulong code);
    }

    public class ElfHash : Hash
    {
        public override ulong hash(ulong code, byte dta)
        {
            
            
            ulong   h = code, high;
            //while ( *s )
            {
                h = ( h << (64/8) ) + dta;
                if ( (high = h & ((ulong) ((ulong) 0xF<<(64-8)))) != 0 )
                    h ^= high >> (64*3/4);
                h &= ~high;
            }
            return h;
        }
    }

    public class PJW_Hash : Hash
    {
        public override ulong hash(ulong code, byte dta)
        {
            int bits = 64;
            int highbits = bits / 8;

            code = (code << (bits / 8)) + dta;
            ulong high = code & (((1ul << (highbits)) - 1)<<(bits-highbits));
            if (high != 0)
            {
                code ^= (high >> (bits * 3 / 4));
                code &= ~high;
            }

            return code;// & 0xFFFFFFFF;
        }
    }
    
    public class ElfHash_Table : Hash
    {
        public static ulong[] table = new ulong[]
        {
            0x0000F500000000F5, 0x0000BE00000000BE, 0x00006C000000006C, 0x00001B000000001B, 0x0000720000000072,
            0x0000620000000062, 0x00004C000000004C, 0x0000EE00000000EE, 0x0000670000000067, 0x0000EA00000000EA,
            0x0000260000000026, 0x0000AF00000000AF, 0x0000390000000039, 0x0000D400000000D4, 0x0000870000000087,
            0x0000880000000088, 0x0000660000000066, 0x0000060000000006, 0x0000130000000013, 0x0000940000000094,
            0x0000F200000000F2, 0x0000D100000000D1, 0x0000020000000002, 0x0000220000000022, 0x00001E000000001E,
            0x0000910000000091, 0x0000830000000083, 0x0000440000000044, 0x00005B000000005B, 0x00001D000000001D,
            0x00005A000000005A, 0x0000290000000029, 0x0000DC00000000DC, 0x0000240000000024, 0x0000200000000020,
            0x0000D700000000D7, 0x0000590000000059, 0x0000EC00000000EC, 0x00008F000000008F, 0x0000330000000033,
            0x00000A000000000A, 0x0000120000000012, 0x0000AA00000000AA, 0x00007E000000007E, 0x0000D300000000D3,
            0x0000370000000037, 0x0000170000000017, 0x0000F600000000F6, 0x0000190000000019, 0x0000E500000000E5,
            0x0000FE00000000FE, 0x0000900000000090, 0x00000B000000000B, 0x0000980000000098, 0x0000930000000093,
            0x0000AE00000000AE, 0x0000500000000050, 0x0000000000000000, 0x00008B000000008B, 0x00007D000000007D,
            0x0000010000000001, 0x0000AC00000000AC, 0x00005C000000005C, 0x0000D900000000D9, 0x0000E300000000E3,
            0x0000FA00000000FA, 0x0000850000000085, 0x0000080000000008, 0x00007C000000007C, 0x0000030000000003,
            0x0000E900000000E9, 0x0000520000000052, 0x00007F000000007F, 0x0000840000000084, 0x0000AB00000000AB,
            0x0000680000000068, 0x00006B000000006B, 0x0000FC00000000FC, 0x0000380000000038, 0x0000EF00000000EF,
            0x0000140000000014, 0x0000C700000000C7, 0x0000420000000042, 0x0000600000000060, 0x0000C800000000C8,
            0x0000700000000070, 0x00009B000000009B, 0x0000A900000000A9, 0x0000FD00000000FD, 0x00000D000000000D,
            0x0000B800000000B8, 0x0000730000000073, 0x0000D500000000D5, 0x0000050000000005, 0x0000970000000097,
            0x0000B000000000B0, 0x0000770000000077, 0x0000B400000000B4, 0x0000280000000028, 0x0000B600000000B6,
            0x0000510000000051, 0x0000100000000010, 0x0000A700000000A7, 0x0000740000000074, 0x0000A500000000A5,
            0x0000070000000007, 0x0000630000000063, 0x0000460000000046, 0x00004E000000004E, 0x00006F000000006F,
            0x0000B300000000B3, 0x0000810000000081, 0x00000E000000000E, 0x00004F000000004F, 0x0000F300000000F3,
            0x0000310000000031, 0x0000450000000045, 0x0000270000000027, 0x0000890000000089, 0x00004A000000004A,
            0x0000BA00000000BA, 0x0000090000000009, 0x0000A200000000A2, 0x00008D000000008D, 0x0000A600000000A6,
            0x00008C000000008C, 0x00006D000000006D, 0x0000570000000057, 0x0000640000000064, 0x0000B100000000B1,
            0x0000F800000000F8, 0x0000D200000000D2, 0x0000580000000058, 0x00005F000000005F, 0x00009F000000009F,
            0x0000470000000047, 0x0000430000000043, 0x00003E000000003E, 0x00000C000000000C, 0x0000230000000023,
            0x0000C600000000C6, 0x00004B000000004B, 0x0000160000000016, 0x0000690000000069, 0x0000AD00000000AD,
            0x0000A000000000A0, 0x00006E000000006E, 0x00002B000000002B, 0x0000CB00000000CB, 0x0000920000000092,
            0x0000C500000000C5, 0x0000790000000079, 0x0000BB00000000BB, 0x0000040000000004, 0x0000990000000099,
            0x0000DD00000000DD, 0x00007B000000007B, 0x0000D800000000D8, 0x0000300000000030, 0x00009D000000009D,
            0x0000F000000000F0, 0x0000A400000000A4, 0x0000BD00000000BD, 0x0000180000000018, 0x0000400000000040,
            0x00000F000000000F, 0x0000DB00000000DB, 0x0000410000000041, 0x0000550000000055, 0x0000FF00000000FF,
            0x00003B000000003B, 0x0000EB00000000EB, 0x0000E200000000E2, 0x00009C000000009C, 0x00005E000000005E,
            0x00009A000000009A, 0x00002E000000002E, 0x0000780000000078, 0x0000DE00000000DE, 0x0000C100000000C1,
            0x00002D000000002D, 0x0000650000000065, 0x00008E000000008E, 0x0000DF00000000DF, 0x0000350000000035,
            0x0000C900000000C9, 0x00002A000000002A, 0x0000860000000086, 0x00003A000000003A, 0x0000E000000000E0,
            0x0000D000000000D0, 0x0000E800000000E8, 0x0000E100000000E1, 0x0000D600000000D6, 0x0000B900000000B9,
            0x0000E700000000E7, 0x0000560000000056, 0x0000BF00000000BF, 0x0000530000000053, 0x0000210000000021,
            0x0000800000000080, 0x0000A100000000A1, 0x0000FB00000000FB, 0x0000CA00000000CA, 0x0000480000000048,
            0x00007A000000007A, 0x0000BC00000000BC, 0x0000C200000000C2, 0x00003F000000003F, 0x0000F100000000F1,
            0x0000150000000015, 0x0000750000000075, 0x0000760000000076, 0x0000250000000025, 0x0000710000000071,
            0x0000DA00000000DA, 0x0000610000000061, 0x00008A000000008A, 0x0000CF00000000CF, 0x0000E600000000E6,
            0x0000A300000000A3, 0x0000B200000000B2, 0x0000960000000096, 0x0000C000000000C0, 0x0000C400000000C4,
            0x00006A000000006A, 0x00005D000000005D, 0x0000A800000000A8, 0x0000F700000000F7, 0x0000B500000000B5,
            0x0000F400000000F4, 0x00003C000000003C, 0x00009E000000009E, 0x0000360000000036, 0x00001A000000001A,
            0x0000ED00000000ED, 0x00001C000000001C, 0x0000F900000000F9, 0x0000490000000049, 0x0000820000000082,
            0x0000C300000000C3, 0x0000CD00000000CD, 0x0000CE00000000CE, 0x0000110000000011, 0x0000B700000000B7,
            0x0000E400000000E4, 0x00001F000000001F, 0x0000CC00000000CC, 0x0000950000000095, 0x0000340000000034,
            0x00002F000000002F, 0x0000320000000032, 0x00003D000000003D, 0x0000540000000054, 0x00004D000000004D,
            0x00002C000000002C

        };
        
        /*
        public static ulong[] table = new ulong[]
        {
            0x0000000000000000, 0x0000000000000001, 0x0000000000000002, 0x0000000000000003, 0x0000000000000004,
            0x0000000000000005, 0x0000000000000006, 0x0000000000000007, 0x0000000000000008, 0x0000000000000009,
            0x000000000000000A, 0x000000000000000B, 0x000000000000000C, 0x000000000000000D, 0x000000000000000E,
            0x000000000000000F, 0x0000000000000010, 0x0000000000000011, 0x0000000000000012, 0x0000000000000013,
            0x0000000000000014, 0x0000000000000015, 0x0000000000000016, 0x0000000000000017, 0x0000000000000018,
            0x0000000000000019, 0x000000000000001A, 0x000000000000001B, 0x000000000000001C, 0x000000000000001D,
            0x000000000000001E, 0x000000000000001F, 0x0000000000000020, 0x0000000000000021, 0x0000000000000022,
            0x0000000000000023, 0x0000000000000024, 0x0000000000000025, 0x0000000000000026, 0x0000000000000027,
            0x0000000000000028, 0x0000000000000029, 0x000000000000002A, 0x000000000000002B, 0x000000000000002C,
            0x000000000000002D, 0x000000000000002E, 0x000000000000002F, 0x0000000000000030, 0x0000000000000031,
            0x0000000000000032, 0x0000000000000033, 0x0000000000000034, 0x0000000000000035, 0x0000000000000036,
            0x0000000000000037, 0x0000000000000038, 0x0000000000000039, 0x000000000000003A, 0x000000000000003B,
            0x000000000000003C, 0x000000000000003D, 0x000000000000003E, 0x000000000000003F, 0x0000000000000040,
            0x0000000000000041, 0x0000000000000042, 0x0000000000000043, 0x0000000000000044, 0x0000000000000045,
            0x0000000000000046, 0x0000000000000047, 0x0000000000000048, 0x0000000000000049, 0x000000000000004A,
            0x000000000000004B, 0x000000000000004C, 0x000000000000004D, 0x000000000000004E, 0x000000000000004F,
            0x0000000000000050, 0x0000000000000051, 0x0000000000000052, 0x0000000000000053, 0x0000000000000054,
            0x0000000000000055, 0x0000000000000056, 0x0000000000000057, 0x0000000000000058, 0x0000000000000059,
            0x000000000000005A, 0x000000000000005B, 0x000000000000005C, 0x000000000000005D, 0x000000000000005E,
            0x000000000000005F, 0x0000000000000060, 0x0000000000000061, 0x0000000000000062, 0x0000000000000063,
            0x0000000000000064, 0x0000000000000065, 0x0000000000000066, 0x0000000000000067, 0x0000000000000068,
            0x0000000000000069, 0x000000000000006A, 0x000000000000006B, 0x000000000000006C, 0x000000000000006D,
            0x000000000000006E, 0x000000000000006F, 0x0000000000000070, 0x0000000000000071, 0x0000000000000072,
            0x0000000000000073, 0x0000000000000074, 0x0000000000000075, 0x0000000000000076, 0x0000000000000077,
            0x0000000000000078, 0x0000000000000079, 0x000000000000007A, 0x000000000000007B, 0x000000000000007C,
            0x000000000000007D, 0x000000000000007E, 0x000000000000007F, 0x0000000000000080, 0x0000000000000081,
            0x0000000000000082, 0x0000000000000083, 0x0000000000000084, 0x0000000000000085, 0x0000000000000086,
            0x0000000000000087, 0x0000000000000088, 0x0000000000000089, 0x000000000000008A, 0x000000000000008B,
            0x000000000000008C, 0x000000000000008D, 0x000000000000008E, 0x000000000000008F, 0x0000000000000090,
            0x0000000000000091, 0x0000000000000092, 0x0000000000000093, 0x0000000000000094, 0x0000000000000095,
            0x0000000000000096, 0x0000000000000097, 0x0000000000000098, 0x0000000000000099, 0x000000000000009A,
            0x000000000000009B, 0x000000000000009C, 0x000000000000009D, 0x000000000000009E, 0x000000000000009F,
            0x00000000000000A0, 0x00000000000000A1, 0x00000000000000A2, 0x00000000000000A3, 0x00000000000000A4,
            0x00000000000000A5, 0x00000000000000A6, 0x00000000000000A7, 0x00000000000000A8, 0x00000000000000A9,
            0x00000000000000AA, 0x00000000000000AB, 0x00000000000000AC, 0x00000000000000AD, 0x00000000000000AE,
            0x00000000000000AF, 0x00000000000000B0, 0x00000000000000B1, 0x00000000000000B2, 0x00000000000000B3,
            0x00000000000000B4, 0x00000000000000B5, 0x00000000000000B6, 0x00000000000000B7, 0x00000000000000B8,
            0x00000000000000B9, 0x00000000000000BA, 0x00000000000000BB, 0x00000000000000BC, 0x00000000000000BD,
            0x00000000000000BE, 0x00000000000000BF, 0x00000000000000C0, 0x00000000000000C1, 0x00000000000000C2,
            0x00000000000000C3, 0x00000000000000C4, 0x00000000000000C5, 0x00000000000000C6, 0x00000000000000C7,
            0x00000000000000C8, 0x00000000000000C9, 0x00000000000000CA, 0x00000000000000CB, 0x00000000000000CC,
            0x00000000000000CD, 0x00000000000000CE, 0x00000000000000CF, 0x00000000000000D0, 0x00000000000000D1,
            0x00000000000000D2, 0x00000000000000D3, 0x00000000000000D4, 0x00000000000000D5, 0x00000000000000D6,
            0x00000000000000D7, 0x00000000000000D8, 0x00000000000000D9, 0x00000000000000DA, 0x00000000000000DB,
            0x00000000000000DC, 0x00000000000000DD, 0x00000000000000DE, 0x00000000000000DF, 0x00000000000000E0,
            0x00000000000000E1, 0x00000000000000E2, 0x00000000000000E3, 0x00000000000000E4, 0x00000000000000E5,
            0x00000000000000E6, 0x00000000000000E7, 0x00000000000000E8, 0x00000000000000E9, 0x00000000000000EA,
            0x00000000000000EB, 0x00000000000000EC, 0x00000000000000ED, 0x00000000000000EE, 0x00000000000000EF,
            0x00000000000000F0, 0x00000000000000F1, 0x00000000000000F2, 0x00000000000000F3, 0x00000000000000F4,
            0x00000000000000F5, 0x00000000000000F6, 0x00000000000000F7, 0x00000000000000F8, 0x00000000000000F9,
            0x00000000000000FA, 0x00000000000000FB, 0x00000000000000FC, 0x00000000000000FD, 0x00000000000000FE,
            0x00000000000000FF
        };
        
        
        public static ulong[] table = new ulong[]
        {
            0xDD1568ED266A9C19, 0xF7D4A929CA4C6CD0, 0x82187437C7AEAEC9, 0xAF9602297A18D79D, 0x61678C35993ADB83,
            0xD676EE10CCC95623, 0x4DA8A4E843A7E6B6, 0xACDE5045A987CE2E, 0xB46EDC749254A794, 0x5D3CF4EDE0783029,
            0x6CC68997AAAD2E38, 0x229B3CB59430CEF6, 0x9E9B722100EE1AFD, 0xEB9A2D120F8B28BB, 0x2400BBD4C5673BDB,
            0x78AF51B26968BB14, 0xE0F1DF53093E31A1, 0xA64A3AB3AFBB002E, 0x00F252E34986BD7F, 0x65212CF1DE4752F2,
            0x97160BB6362BE82E, 0x1A618D53817AB7CB, 0xE4A3B35546737268, 0x63454F2E7F61A10E, 0x0E7A891CF0EF3B41,
            0xC2F5BE08651659F8, 0x55233A613E6C35F4, 0xA44EBB4207C1EADB, 0x65A083440FBBB9E7, 0x534EA9CF1FC11529,
            0xA88E0E3CF9F580A7, 0xB92C5CEF109CA9A6, 0xF974174D7E21B031, 0x016CA0DF782F56B6, 0xE39B0BC94F4E25E0,
            0x70F965998EEE1843, 0xAD893A054BF9D0F4, 0x2788E3B9E2D94C4D, 0x8FB4C78876D69622, 0x53C22477AD91DC5C,
            0x28B45BDCFC2AC6A2, 0xBE415A134935E95B, 0x1AF7C85BAFB90038, 0xF92A7509138DF934, 0x84CCFC850D0D9EBD,
            0x0C2A5795FAD10CBB, 0x90C63A5589F3C95D, 0x4E7A8A91F75E1514, 0x98DA6710638B9B5E, 0x226E5CDD04C5787B,
            0xCDE3463CC34235CB, 0x904589FA59B744FC, 0xAF9BE50C4568133E, 0x6713A9E2B52D132D, 0x893A2AA8AC38EE9F,
            0x4E93DC918F79B405, 0x48DAFFE838814AAB, 0xB9D6583927962B61, 0x9E8145DBFA53C312, 0xE52DE9000FA32BCF,
            0x23DA6BD7210B946E, 0x640B26E95C17EF61, 0x0DC785372EBD58C1, 0xC6101BFC807CF5E6, 0xE66B4553F10AB272,
            0x1B4ACAF7AB4A2E21, 0x6CF6840C7879D355, 0xE08D078F9A863E73, 0x1704030ECFFC6FCC, 0xBB4D7D20CC4DD446,
            0x6808D470AE7FF362, 0x4FE9A1A49169D1E3, 0x572C89343D247F3A, 0xB2046C33C0D7EF17, 0xEF6C78D596841352,
            0x21F46BB2FC830DC3, 0x58CC51F9CC10F65D, 0xF7E49C553B530416, 0x46BBD6681B458B93, 0xBA5F597A188CE161,
            0x856E6574583AE23D, 0xC58A1E741ACF0E76, 0x4F580B87E399568E, 0x92B5D75150B4AD0F, 0x6CBCB28F908A9B36,
            0x65B1DC62872471E7, 0xEDB3CAA2E18075C3, 0x55DE5F1904ADEE08, 0x264E2E3CA039FE39, 0x9D01F679D2D04747,
            0xA1672862EE62BCEC, 0x7F1DCCE31D421529, 0x73E9439536A9A705, 0x0DEE26D45952E84F, 0xAEDC0EE80FDAD814,
            0x511C3A5F1A6079F6, 0x02C7F3722BC2516F, 0x769044458B6EE56F, 0x27CC0E91F9A7AAC4, 0x9056CD7D5EE07298,
            0x8EBA55723E191746, 0xC104C633F8AE15EF, 0x4663BE45B514D3C6, 0x0E53D1C0BE3D6D85, 0xF791BE7629B54082,
            0x6F7E71A008EAAF06, 0xA92268CE75CE75A4, 0x6AA0EADCE27F2846, 0x0DD57D91A6774454, 0x1E44C36F1B21717B,
            0x141A623887F3FECA, 0x346A326660CFE6A7, 0x1CBD19380E46FACB, 0xD95F524DE900EB68, 0x9242EFFD5039784A,
            0x49EAB4F3324DA1A9, 0xDAD2B6504DB4C879, 0xD8867B4A2CD78EC1, 0x8D4AA99A3A58A76E, 0x16791AB348A987FC,
            0xE6A25AB06E14FBE0, 0x17C135DB79E1D068, 0xDDB8231ED0BD85A2, 0xFD3C200A76B65B86, 0x623E8DF3672E5049,
            0xEF0736C01D96BD30, 0x9EE40EA39F20B3C3, 0xE1B3B178A596CAC4, 0x52BE9304EC528DAF, 0x05176DBA3E4D4572,
            0xE8B75B6450690ECE, 0x470A969182D6E67F, 0x2F6073AD625D7416, 0xD0153612B7F3B591, 0x893339C3760BFB05,
            0x58D242AFE82B865F, 0x86AA4EBAFE4661A2, 0x0559D402F95CCEDE, 0x969EEC1E48BCC354, 0xA26ADCADC6F5C301,
            0x72F067F1C01F2953, 0xC53E8A9DE0CEE815, 0xE8829CE54E8E9DD8, 0xDA6871D0F66A7C81, 0xAE04127A4B8B1BFD,
            0xBEA440ADDBA4CE51, 0x1F85C25B0CD8639F, 0x44966FB70F8D0C8E, 0x424121EF0CE736FD, 0xF426C20C36ED2AB7,
            0x5FF875250796C489, 0x1F337C1819FDA603, 0xA637925183BBB136, 0xCCB62E8F8515CF03, 0x197C06678C579E3C,
            0x18302BF2B89AD7AE, 0xCF8BF05610633B87, 0x98657A9C74835C67, 0xCF3CC2C506B55764, 0xE0F152EB386A3F22,
            0x810273BCD72B6F54, 0x8ACD747ACE1CAD44, 0xCCB589E4F8A6B18C, 0x457DF4659942C275, 0x7A5E096AEE45C41D,
            0x1766344B7D4978C5, 0xEB6594260CEE02DF, 0x43E7AE53B893E620, 0x1AD10F2DFE86E312, 0x8C357D11D4CF91D2,
            0x9E77B0523E874391, 0x631343EBCBA0B366, 0xB926E30677257D84, 0x93F5B21616FE098C, 0x13294CF7A4770B6C,
            0xA6A786B75344E0BC, 0xBB447DD26C585513, 0x3F3202DE8E07CA9D, 0x815FDA9E18FB0718, 0xA98557927C4971D3,
            0x6C5D8F520B807A6F, 0xE72CB6C9486294BD, 0x5A90C1BE0DD68BCD, 0x4E8126C9E26A4BEF, 0x1485F5792FC801FE,
            0xBADB2A19ACD4C1B8, 0x18750FDA836E7B42, 0x487FAC5F2220D1EE, 0x1822336DB4AD71F6, 0xF9351EC184A786BA,
            0x0665502F5FCE701F, 0x993105F93075B1F3, 0x813699E6F847ED06, 0x58D70E4C42E2FDB8, 0x260A1E145E5FB9DA,
            0xF64AE6C67004D1CF, 0x5BA50A7EAD159499, 0xA0723B5571757946, 0x3F740698BDD54CA2, 0x86C788BC62A35D5D,
            0xACEE750C98795067, 0x9840601FAF9FAB27, 0xAA27035F1A66B17A, 0x8A89C6CE8B9E1ECC, 0x684EBC7D5C53415C,
            0xAD8DF922AC9EAC03, 0xA146DFD1870989CF, 0x3B5493343D8D389E, 0x19F2D7DA5C6C140D, 0x71C15DC6D671A44B,
            0xEF994D456FE50142, 0x68CFFD14C62C6C13, 0x4D42D916F0ED1A7A, 0x0A89C1A5A6F27F53, 0x897E1790F4B85F03,
            0x02F7F84194EE78C9, 0x04CBD8A43D9EBB38, 0x93A583BCCACB42CD, 0x6556B4E31626B656, 0x10897E2A54D4F6EE,
            0xA9CE370DCA3CA187, 0x036AA1CE2DCF41FA, 0x5A6B31F7608C2CE5, 0x979A033793E7078A, 0xEC6B44C5D156CEA2,
            0x60254A55C985FEFC, 0x6C528563EEEAA343, 0x04628EAE2547BF57, 0x1AF08E2DA93A5795, 0x4F9C09978C2A9F27,
            0x5629B165ADDBCA03, 0x780C873BCE4BCCE1, 0xA72825C29AFF21D9, 0x6BC8B2206A4EB2BF, 0xD4BAB51101FA656E,
            0xB82B92272546763F, 0xA342935BAE3AF04B, 0xB92C705CEE601BE5, 0x8074E696A7C44FF8, 0xDE82A2AEA653CA4D,
            0x66F2F7E244C1C32A, 0xBE8C357E84347F40, 0x3D1DAAFFA3C20690, 0x69EC750B3AC98639, 0x613A736C4155FD98,
            0x2ECDBE512B29126D, 0xA8ECD6ED83B2A0AA, 0xE5EAEA665C504C2D, 0x19B04964B59DA76B, 0xEC42376B7C81863E,
            0xC858013FFB5B9A1A, 0x40EAAEC123357EE3, 0xFF945F045250CC57, 0x887F77C04A7E5A21, 0x58184853BD2E6EED,
            0x48AB51B9F17154E9
        };*/
        
        public override ulong hash(ulong code, byte dta)
        {
            ulong   h = code, high;
            //while ( *s )
            {
                h = ( h << (64/8) ) + table[dta];
                if ( (high = h & ((ulong) ((ulong) 0xF<<(64-8)))) != 0 )
                    h ^= high >> (64*3/4);
                h &= ~high;
            }
            return h;
        }
        
        
        public override ulong hash(ulong code, char v)
        {
            //code = hash(code, (byte)'C');
            return hash(code, (ushort) v);
        }

        public override ulong hash(ulong code, bool v)
        {
            //code = hash(code, (byte)'B');
            return hash(code, v ? 0xFF : 0x00);
        }

        
        public override ulong hash(ulong code, ushort v)
        {
            //code = hash(code, (byte)'S');
            return hash(hash(code, (byte) v), (byte)(v>>8));
        }
        
        public override ulong hash(ulong code, uint v)
        {
            //code = hash(code, (byte)'U');
            return hash(hash(hash(hash(code, (byte) v), (byte) (v >> 8)), (byte) (v >> 16)), (byte) (v >> 24));
        }

        public override ulong hash(ulong code, ulong v)
        {
            //code = hash(code, (byte)'L');

            for (int i = 0; i < 8; i++)
            {
                code = hash(code, (byte) v);
                v >>= 8;
            }

            return code;
        }

        public override ulong hash(ulong code, float v)
        {
            //code = hash(code, (byte)'f');
            return hash(code, (ulong) BitConverter.DoubleToInt64Bits(v));
        }

        public override ulong hash(ulong code, double v)
        {
            //code = hash(code, (byte)'d');
            return hash(code, (ulong) BitConverter.DoubleToInt64Bits(v));
        }

        public override ulong hash(ulong code, sbyte v)
        {
            //code = hash(code, (byte)'b');
            return hash(code, (byte) v);
        }

        public override ulong hash(ulong code, int v)
        {
            //code = hash(code, (byte)'i');
            return hash(code, (uint) v);
        }
        
        public override ulong hash(ulong code, long v)
        {
            //code = hash(code, (byte)'l');
            return hash(code, (uint) v);
        }

        public override ulong hash(ulong code, String? S)
        {
            if (ReferenceEquals(S, null))
            {
                return hash(code, (Object?) null);
            }
            else
            {
                int l = S.Length;
                //code = hash(code, (byte)'s');
                code = hash(code, S.Length);
                for (int i = 0; i < l; i++) code = hash(code, S[i]);
                code = hash(code, (byte) 0);
            }

            return code;
        }
    }
    
    public class HashHelp : Hash
    {
        public static ulong[] table = new ulong[]
        {
            0xDD1568ED266A9C19, 0xF7D4A929CA4C6CD0, 0x82187437C7AEAEC9, 0xAF9602297A18D79D, 0x61678C35993ADB83,
            0xD676EE10CCC95623, 0x4DA8A4E843A7E6B6, 0xACDE5045A987CE2E, 0xB46EDC749254A794, 0x5D3CF4EDE0783029,
            0x6CC68997AAAD2E38, 0x229B3CB59430CEF6, 0x9E9B722100EE1AFD, 0xEB9A2D120F8B28BB, 0x2400BBD4C5673BDB,
            0x78AF51B26968BB14, 0xE0F1DF53093E31A1, 0xA64A3AB3AFBB002E, 0x00F252E34986BD7F, 0x65212CF1DE4752F2,
            0x97160BB6362BE82E, 0x1A618D53817AB7CB, 0xE4A3B35546737268, 0x63454F2E7F61A10E, 0x0E7A891CF0EF3B41,
            0xC2F5BE08651659F8, 0x55233A613E6C35F4, 0xA44EBB4207C1EADB, 0x65A083440FBBB9E7, 0x534EA9CF1FC11529,
            0xA88E0E3CF9F580A7, 0xB92C5CEF109CA9A6, 0xF974174D7E21B031, 0x016CA0DF782F56B6, 0xE39B0BC94F4E25E0,
            0x70F965998EEE1843, 0xAD893A054BF9D0F4, 0x2788E3B9E2D94C4D, 0x8FB4C78876D69622, 0x53C22477AD91DC5C,
            0x28B45BDCFC2AC6A2, 0xBE415A134935E95B, 0x1AF7C85BAFB90038, 0xF92A7509138DF934, 0x84CCFC850D0D9EBD,
            0x0C2A5795FAD10CBB, 0x90C63A5589F3C95D, 0x4E7A8A91F75E1514, 0x98DA6710638B9B5E, 0x226E5CDD04C5787B,
            0xCDE3463CC34235CB, 0x904589FA59B744FC, 0xAF9BE50C4568133E, 0x6713A9E2B52D132D, 0x893A2AA8AC38EE9F,
            0x4E93DC918F79B405, 0x48DAFFE838814AAB, 0xB9D6583927962B61, 0x9E8145DBFA53C312, 0xE52DE9000FA32BCF,
            0x23DA6BD7210B946E, 0x640B26E95C17EF61, 0x0DC785372EBD58C1, 0xC6101BFC807CF5E6, 0xE66B4553F10AB272,
            0x1B4ACAF7AB4A2E21, 0x6CF6840C7879D355, 0xE08D078F9A863E73, 0x1704030ECFFC6FCC, 0xBB4D7D20CC4DD446,
            0x6808D470AE7FF362, 0x4FE9A1A49169D1E3, 0x572C89343D247F3A, 0xB2046C33C0D7EF17, 0xEF6C78D596841352,
            0x21F46BB2FC830DC3, 0x58CC51F9CC10F65D, 0xF7E49C553B530416, 0x46BBD6681B458B93, 0xBA5F597A188CE161,
            0x856E6574583AE23D, 0xC58A1E741ACF0E76, 0x4F580B87E399568E, 0x92B5D75150B4AD0F, 0x6CBCB28F908A9B36,
            0x65B1DC62872471E7, 0xEDB3CAA2E18075C3, 0x55DE5F1904ADEE08, 0x264E2E3CA039FE39, 0x9D01F679D2D04747,
            0xA1672862EE62BCEC, 0x7F1DCCE31D421529, 0x73E9439536A9A705, 0x0DEE26D45952E84F, 0xAEDC0EE80FDAD814,
            0x511C3A5F1A6079F6, 0x02C7F3722BC2516F, 0x769044458B6EE56F, 0x27CC0E91F9A7AAC4, 0x9056CD7D5EE07298,
            0x8EBA55723E191746, 0xC104C633F8AE15EF, 0x4663BE45B514D3C6, 0x0E53D1C0BE3D6D85, 0xF791BE7629B54082,
            0x6F7E71A008EAAF06, 0xA92268CE75CE75A4, 0x6AA0EADCE27F2846, 0x0DD57D91A6774454, 0x1E44C36F1B21717B,
            0x141A623887F3FECA, 0x346A326660CFE6A7, 0x1CBD19380E46FACB, 0xD95F524DE900EB68, 0x9242EFFD5039784A,
            0x49EAB4F3324DA1A9, 0xDAD2B6504DB4C879, 0xD8867B4A2CD78EC1, 0x8D4AA99A3A58A76E, 0x16791AB348A987FC,
            0xE6A25AB06E14FBE0, 0x17C135DB79E1D068, 0xDDB8231ED0BD85A2, 0xFD3C200A76B65B86, 0x623E8DF3672E5049,
            0xEF0736C01D96BD30, 0x9EE40EA39F20B3C3, 0xE1B3B178A596CAC4, 0x52BE9304EC528DAF, 0x05176DBA3E4D4572,
            0xE8B75B6450690ECE, 0x470A969182D6E67F, 0x2F6073AD625D7416, 0xD0153612B7F3B591, 0x893339C3760BFB05,
            0x58D242AFE82B865F, 0x86AA4EBAFE4661A2, 0x0559D402F95CCEDE, 0x969EEC1E48BCC354, 0xA26ADCADC6F5C301,
            0x72F067F1C01F2953, 0xC53E8A9DE0CEE815, 0xE8829CE54E8E9DD8, 0xDA6871D0F66A7C81, 0xAE04127A4B8B1BFD,
            0xBEA440ADDBA4CE51, 0x1F85C25B0CD8639F, 0x44966FB70F8D0C8E, 0x424121EF0CE736FD, 0xF426C20C36ED2AB7,
            0x5FF875250796C489, 0x1F337C1819FDA603, 0xA637925183BBB136, 0xCCB62E8F8515CF03, 0x197C06678C579E3C,
            0x18302BF2B89AD7AE, 0xCF8BF05610633B87, 0x98657A9C74835C67, 0xCF3CC2C506B55764, 0xE0F152EB386A3F22,
            0x810273BCD72B6F54, 0x8ACD747ACE1CAD44, 0xCCB589E4F8A6B18C, 0x457DF4659942C275, 0x7A5E096AEE45C41D,
            0x1766344B7D4978C5, 0xEB6594260CEE02DF, 0x43E7AE53B893E620, 0x1AD10F2DFE86E312, 0x8C357D11D4CF91D2,
            0x9E77B0523E874391, 0x631343EBCBA0B366, 0xB926E30677257D84, 0x93F5B21616FE098C, 0x13294CF7A4770B6C,
            0xA6A786B75344E0BC, 0xBB447DD26C585513, 0x3F3202DE8E07CA9D, 0x815FDA9E18FB0718, 0xA98557927C4971D3,
            0x6C5D8F520B807A6F, 0xE72CB6C9486294BD, 0x5A90C1BE0DD68BCD, 0x4E8126C9E26A4BEF, 0x1485F5792FC801FE,
            0xBADB2A19ACD4C1B8, 0x18750FDA836E7B42, 0x487FAC5F2220D1EE, 0x1822336DB4AD71F6, 0xF9351EC184A786BA,
            0x0665502F5FCE701F, 0x993105F93075B1F3, 0x813699E6F847ED06, 0x58D70E4C42E2FDB8, 0x260A1E145E5FB9DA,
            0xF64AE6C67004D1CF, 0x5BA50A7EAD159499, 0xA0723B5571757946, 0x3F740698BDD54CA2, 0x86C788BC62A35D5D,
            0xACEE750C98795067, 0x9840601FAF9FAB27, 0xAA27035F1A66B17A, 0x8A89C6CE8B9E1ECC, 0x684EBC7D5C53415C,
            0xAD8DF922AC9EAC03, 0xA146DFD1870989CF, 0x3B5493343D8D389E, 0x19F2D7DA5C6C140D, 0x71C15DC6D671A44B,
            0xEF994D456FE50142, 0x68CFFD14C62C6C13, 0x4D42D916F0ED1A7A, 0x0A89C1A5A6F27F53, 0x897E1790F4B85F03,
            0x02F7F84194EE78C9, 0x04CBD8A43D9EBB38, 0x93A583BCCACB42CD, 0x6556B4E31626B656, 0x10897E2A54D4F6EE,
            0xA9CE370DCA3CA187, 0x036AA1CE2DCF41FA, 0x5A6B31F7608C2CE5, 0x979A033793E7078A, 0xEC6B44C5D156CEA2,
            0x60254A55C985FEFC, 0x6C528563EEEAA343, 0x04628EAE2547BF57, 0x1AF08E2DA93A5795, 0x4F9C09978C2A9F27,
            0x5629B165ADDBCA03, 0x780C873BCE4BCCE1, 0xA72825C29AFF21D9, 0x6BC8B2206A4EB2BF, 0xD4BAB51101FA656E,
            0xB82B92272546763F, 0xA342935BAE3AF04B, 0xB92C705CEE601BE5, 0x8074E696A7C44FF8, 0xDE82A2AEA653CA4D,
            0x66F2F7E244C1C32A, 0xBE8C357E84347F40, 0x3D1DAAFFA3C20690, 0x69EC750B3AC98639, 0x613A736C4155FD98,
            0x2ECDBE512B29126D, 0xA8ECD6ED83B2A0AA, 0xE5EAEA665C504C2D, 0x19B04964B59DA76B, 0xEC42376B7C81863E,
            0xC858013FFB5B9A1A, 0x40EAAEC123357EE3, 0xFF945F045250CC57, 0x887F77C04A7E5A21, 0x58184853BD2E6EED,
            0x48AB51B9F17154E9
        };
        
        const int bits = 64;
        const int highbits = bits / 8;
        const ulong mask = (((1ul << (highbits)) - 1) << (bits - highbits));

        public override ulong hash(ulong code, byte dta)
        {
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            return code;// & 0xFFFFFFFF;
        }
        
        
        public override ulong hash(ulong code, char _v)
        {
            ushort v = (ushort) _v;
            
            int dta;

            dta = (byte) v;
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            return code;
        }

        public override ulong hash(ulong code, bool v)
        {
            //code = hash(code, (byte)'B');
            {
                int key = (int) ((~code * table[v ? 0xFF : 0x00]) >> 23);

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            return code;
        }

        public override ulong hash(ulong code, short _v)
        {
            //code = hash(code, (byte)'S');
            //return hash(hash(code, (byte) v), (byte)(v>>8));

            ushort v = (ushort) _v;
            
            int dta;

            dta = (byte) v;
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            return code;
        }
        
        public override ulong hash(ulong code, ushort v)
        {
            //code = hash(code, (byte)'S');
            //return hash(hash(code, (byte) v), (byte)(v>>8));

            int dta;

            dta = (byte) v;
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);

            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            return code;
        }
        
        public override ulong hash(ulong code, uint v)
        {
            //code = hash(code, (byte)'U');
            //return hash(hash(hash(hash(code, (byte) v), (byte) (v >> 8)), (byte) (v >> 16)), (byte) (v >> 24));

            int dta;

            dta = (byte) v;
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>16);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>24);

            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            return code;
        }

        public override ulong hash(ulong code, ulong v)
        {
            //code = hash(code, (byte)'L');

            int dta;

            dta = (byte) v;
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>16);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>24);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>32);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            dta = (byte) (v>>40);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            dta = (byte) (v>>48);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>56);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            return code;
        }

        public override ulong hash(ulong code, float _v)
        {
            //code = hash(code, (byte)'f');
            ulong v = (ulong) BitConverter.DoubleToInt64Bits(_v);
            
            
            int dta;

            dta = (byte) v;
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>16);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>24);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>32);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            dta = (byte) (v>>40);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            dta = (byte) (v>>48);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>56);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            return code;
        }

        public override ulong hash(ulong code, double _v)
        {
            //code = hash(code, (byte)'d');
            ulong v =(ulong) BitConverter.DoubleToInt64Bits(_v);

            int dta;

            dta = (byte) v;
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>16);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>24);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>32);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            dta = (byte) (v>>40);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            dta = (byte) (v>>48);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>56);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            return code;
        }

        public override ulong hash(ulong code, sbyte _v)
        {
            int dta = (byte) _v;
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            return code;
        }

        public override ulong hash(ulong code, int _v)
        {
            uint v = (uint) _v;

            int dta;
            
            dta = (byte) (v);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>16);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>24);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            return code;
        }
        
        public override ulong hash(ulong code, long _v)
        {
            //code = hash(code, (byte)'L');

            ulong v = (ulong) _v;
            
            int dta;

            dta = (byte) v;
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>8);
            
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>16);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>24);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>32);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            dta = (byte) (v>>40);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            dta = (byte) (v>>48);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }

            dta = (byte) (v>>56);
            {
                uint key = (~(uint)code * (uint)table[dta])>>13;

                code = (code << (bits / 8)) + (uint) key;
                ulong high = code & mask;
                if (high != 0)
                {
                    code ^= (high >> (bits * 3 / 4));
                    code &= ~high;
                }
            }
            
            return code;
        }

        public override ulong hash(ulong code, String? S)
        {
            int dta;
            uint v;
            
            if (ReferenceEquals(S, null))
            {
                return hash(code, (Object?) null);
            }
            else
            {
                v = (uint) S.Length;
                
                dta = (byte) v;
            
                {
                    uint key = (~(uint)code * (uint)table[dta])>>13;

                    code = (code << (bits / 8)) + (uint) key;
                    ulong high = code & mask;
                    if (high != 0)
                    {
                        code ^= (high >> (bits * 3 / 4));
                        code &= ~high;
                    }
                }

                dta = (byte) (v>>8);
            
                {
                    uint key = (~(uint)code * (uint)table[dta])>>13;

                    code = (code << (bits / 8)) + (uint) key;
                    ulong high = code & mask;
                    if (high != 0)
                    {
                        code ^= (high >> (bits * 3 / 4));
                        code &= ~high;
                    }
                }

                dta = (byte) (v>>16);
                {
                    uint key = (~(uint)code * (uint)table[dta])>>13;

                    code = (code << (bits / 8)) + (uint) key;
                    ulong high = code & mask;
                    if (high != 0)
                    {
                        code ^= (high >> (bits * 3 / 4));
                        code &= ~high;
                    }
                }

                dta = (byte) (v>>24);

                {
                    uint key = (~(uint)code * (uint)table[dta])>>13;

                    code = (code << (bits / 8)) + (uint) key;
                    ulong high = code & mask;
                    if (high != 0)
                    {
                        code ^= (high >> (bits * 3 / 4));
                        code &= ~high;
                    }
                }
                
                int l = S.Length;
                //code = hash(code, (byte)'s');
                //code = hash(code, S.Length);
                for (int i = 0; i < l; i++)
                {
                    v = S[i];
            
                    dta = (byte) (v);
                    {
                        uint key = (~(uint)code * (uint)table[dta])>>13;

                        code = (code << (bits / 8)) + (uint) key;
                        ulong high = code & mask;
                        if (high != 0)
                        {
                            code ^= (high >> (bits * 3 / 4));
                            code &= ~high;
                        }
                    }
                    
                    dta = (byte) (v>>8);
                    {
                        uint key = (~(uint)code * (uint)table[dta])>>13;

                        code = (code << (bits / 8)) + (uint) key;
                        ulong high = code & mask;
                        if (high != 0)
                        {
                            code ^= (high >> (bits * 3 / 4));
                            code &= ~high;
                        }
                    }

                }
                
                dta = (byte) 0;
                {
                    uint key = (~(uint)code * (uint)table[dta])>>13;

                    code = (code << (bits / 8)) + (uint) key;
                    ulong high = code & mask;
                    if (high != 0)
                    {
                        code ^= (high >> (bits * 3 / 4));
                        code &= ~high;
                    }
                }
            }

            return code;
        }
        
    }

}
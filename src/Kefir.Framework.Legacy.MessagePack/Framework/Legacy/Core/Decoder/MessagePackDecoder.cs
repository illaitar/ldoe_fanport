// PORTED_CLASS: Framework.Legacy.Core.Decoder.MessagePackDecoder
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Legacy.Core.RealBits;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Decoder
{
    public class MessagePackDecoder : Decoder
    {
        // PORTED_RVA: 0x8902fa8
        public MessagePackDecoder()
        {
        }

        // PORTED_RVA: 0x8901880
        public override IValue Decode(byte[] data)
        {
            return Decode(new MemoryStream(data));
        }

        // PORTED_RVA: 0x89018ec
        private IValue Decode(MemoryStream stream)
        {
            int code = stream.ReadByte();
            switch (code >> 4)
            {
                case 0:
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                    return PositiveFixNum(code);
                case 8:
                    return Map(stream, code & 0x0F);
                case 9:
                    return Array(stream, code & 0x0F);
                case 10:
                case 11:
                    return Str(stream, code & 0x1F);
                case 14:
                case 15:
                    return NegativeFixNum(code);
            }
            switch (code)
            {
                case 0xC0:
                    return Nil();
                case 0xC2:
                    return False();
                case 0xC3:
                    return True();
                case 0xC4:
                    return Bin8(stream);
                case 0xC5:
                    return Bin16(stream);
                case 0xC6:
                    return Bin32(stream);
                case 0xCA:
                    return Real32(stream);
                case 0xCB:
                    return Real64(stream);
                case 0xCC:
                    return UnsignedInt8(stream);
                case 0xCD:
                    return UnsignedInt16(stream);
                case 0xCE:
                    return UnsignedInt32(stream);
                case 0xCF:
                    return UnsignedInt64(stream);
                case 0xD0:
                    return SignedInt8(stream);
                case 0xD1:
                    return SignedInt16(stream);
                case 0xD2:
                    return SignedInt32(stream);
                case 0xD3:
                    return SignedInt64(stream);
                case 0xD9:
                    return Str8(stream);
                case 0xDA:
                    return Str16(stream);
                case 0xDB:
                    return Str32(stream);
                case 0xDC:
                    return Array16(stream);
                case 0xDD:
                    return Array32(stream);
                case 0xDE:
                    return Map16(stream);
                case 0xDF:
                    return Map32(stream);
                default:
                    throw new Exception();
            }
        }

        // PORTED_RVA: 0x8901bb8
        private IValue PositiveFixNum(int value)
        {
            return new ByteValue((byte)value);
        }

        // PORTED_RVA: 0x8901c14
        private IValue Map(MemoryStream stream, long length)
        {
            IDictionary<string, IValue> dict = new Dictionary<string, IValue>();
            for (int i = 0; i < length; i++)
            {
                IValue key = Decode(stream);
                IValue value = Decode(stream);
                dict.Add(key.AsString(), value);
            }
            return new DictionaryValue(dict);
        }

        // PORTED_RVA: 0x8901e00
        private IValue Array(MemoryStream stream, long length)
        {
            IList<IValue> list = new List<IValue>();
            for (int i = 0; i < length; i++)
            {
                list.Add(Decode(stream));
            }
            return new ListValue(list);
        }

        // PORTED_RVA: 0x8901f58
        private IValue Str(MemoryStream stream, long length)
        {
            return new StringValue(ToString(stream, length));
        }

        // PORTED_RVA: 0x8901fd4
        private IValue NegativeFixNum(int code)
        {
            return new IntValue((sbyte)code);
        }

        // PORTED_RVA: 0x8902030
        private IValue Nil()
        {
            return new NullValue();
        }

        // PORTED_RVA: 0x8902084
        private IValue True()
        {
            return new BoolValue(true);
        }

        // PORTED_RVA: 0x89020dc
        private IValue False()
        {
            return new BoolValue(false);
        }

        // PORTED_RVA: 0x8902134
        private IValue SignedInt8(MemoryStream stream)
        {
            return new IntValue(ToSByte(stream));
        }

        // PORTED_RVA: 0x89021b4
        private IValue SignedInt16(MemoryStream stream)
        {
            return new ShortValue(ToInt16(stream));
        }

        // PORTED_RVA: 0x8902230
        private IValue SignedInt32(MemoryStream stream)
        {
            return new IntValue(ToInt32(stream));
        }

        // PORTED_RVA: 0x890229c
        private IValue SignedInt64(MemoryStream stream)
        {
            return new LongValue(ToInt64(stream));
        }

        // PORTED_RVA: 0x8902308
        private IValue UnsignedInt8(MemoryStream stream)
        {
            return new ByteValue(ToByte(stream));
        }

        // PORTED_RVA: 0x8902388
        private IValue UnsignedInt16(MemoryStream stream)
        {
            return new IntValue(ToUInt16(stream));
        }

        // PORTED_RVA: 0x89023f4
        private IValue UnsignedInt32(MemoryStream stream)
        {
            return new LongValue(ToUInt32(stream));
        }

        // PORTED_RVA: 0x8902460
        private IValue UnsignedInt64(MemoryStream stream)
        {
            return new LongValue(ToUInt64(stream));
        }

        // PORTED_RVA: 0x89024cc
        private IValue Real32(MemoryStream stream)
        {
            return new FloatValue(ToSingle(stream));
        }

        // PORTED_RVA: 0x8902548
        private IValue Real64(MemoryStream stream)
        {
            return new DoubleValue(ToDouble(stream));
        }

        // PORTED_RVA: 0x89025b8
        private IValue Bin8(MemoryStream stream)
        {
            return new ByteArrayValue(ToByteArray(stream, ToByte(stream)));
        }

        // PORTED_RVA: 0x8902644
        private IValue Bin16(MemoryStream stream)
        {
            return new ByteArrayValue(ToByteArray(stream, ToUInt16(stream)));
        }

        // PORTED_RVA: 0x89026bc
        private IValue Bin32(MemoryStream stream)
        {
            return new ByteArrayValue(ToByteArray(stream, ToUInt32(stream)));
        }

        // PORTED_RVA: 0x8902734
        private IValue Str8(MemoryStream stream)
        {
            return Str(stream, ToByte(stream));
        }

        // PORTED_RVA: 0x8902778
        private IValue Str16(MemoryStream stream)
        {
            return Str(stream, ToUInt16(stream));
        }

        // PORTED_RVA: 0x89027a8
        private IValue Str32(MemoryStream stream)
        {
            return Str(stream, ToUInt32(stream));
        }

        // PORTED_RVA: 0x89027d4
        private IValue Array16(MemoryStream stream)
        {
            return Array(stream, ToUInt16(stream));
        }

        // PORTED_RVA: 0x8902804
        private IValue Array32(MemoryStream stream)
        {
            return Array(stream, ToUInt32(stream));
        }

        // PORTED_RVA: 0x8902830
        private IValue Map16(MemoryStream stream)
        {
            return Map(stream, ToUInt16(stream));
        }

        // PORTED_RVA: 0x8902860
        private IValue Map32(MemoryStream stream)
        {
            return Map(stream, ToUInt32(stream));
        }

        // PORTED_RVA: 0x890288c
        private sbyte ToSByte(MemoryStream stream)
        {
            return (sbyte)stream.ReadByte();
        }

        // PORTED_RVA: 0x89028b8
        private short ToInt16(MemoryStream stream)
        {
            byte[] bytes = new byte[]
            {
                (byte)stream.ReadByte(),
                (byte)stream.ReadByte()
            };
            return GetInt16(bytes);
        }

        // PORTED_RVA: 0x8902960
        private int ToInt32(MemoryStream stream)
        {
            byte[] bytes = new byte[4];
            stream.Read(bytes, 0, 4);
            return GetInt32(bytes);
        }

        // PORTED_RVA: 0x89029ec
        private long ToInt64(MemoryStream stream)
        {
            byte[] bytes = new byte[8];
            stream.Read(bytes, 0, 8);
            return GetLong(bytes);
        }

        // PORTED_RVA: 0x8902a78
        private byte ToByte(MemoryStream stream)
        {
            return (byte)stream.ReadByte();
        }

        // PORTED_RVA: 0x8902aa4
        private ushort ToUInt16(MemoryStream stream)
        {
            byte[] bytes = new byte[]
            {
                (byte)stream.ReadByte(),
                (byte)stream.ReadByte()
            };
            return GetUInt16(bytes);
        }

        // PORTED_RVA: 0x8902b60
        private uint ToUInt32(MemoryStream stream)
        {
            byte[] bytes = new byte[4];
            stream.Read(bytes, 0, 4);
            return GetUInt32(bytes);
        }

        // PORTED_RVA: 0x8902bec
        private long ToUInt64(MemoryStream stream)
        {
            byte[] bytes = new byte[8];
            stream.Read(bytes, 0, 8);
            return GetLong(bytes);
        }

        // PORTED_RVA: 0x8902c78
        private float ToSingle(MemoryStream stream)
        {
            return new Float32Bits(stream).Value;
        }

        // PORTED_RVA: 0x8902c98
        private double ToDouble(MemoryStream stream)
        {
            byte[] bytes = new byte[8];
            stream.Read(bytes, 0, 8);
            return GetDouble(bytes);
        }

        // PORTED_RVA: 0x8902d28
        private byte[] ToByteArray(MemoryStream stream, long length)
        {
            if (stream.Length - stream.Position < length)
            {
                throw new Exception();
            }
            byte[] bytes = new byte[length];
            stream.Read(bytes, 0, (int)length);
            return bytes;
        }

        // PORTED_RVA: 0x8902e18
        private string ToString(MemoryStream stream, long length)
        {
            return Encoding.UTF8.GetString(ToByteArray(stream, length));
        }

        // PORTED_RVA: 0x8902e68
        private short GetInt16(byte[] bytes)
        {
            return BitConverter.ToInt16(new byte[] { bytes[1], bytes[0] }, 0);
        }

        // PORTED_RVA: 0x8902f00
        private int GetInt32(byte[] bytes)
        {
            uint u = (uint)BitConverter.ToInt32(bytes, 0);
            u = ((u & 0xFF00FF00u) >> 8) | ((u & 0x00FF00FFu) << 8);
            return (int)((u >> 16) | (u << 16));
        }

        // PORTED_RVA: 0x8902f20
        private long GetLong(byte[] bytes)
        {
            ulong u = (ulong)BitConverter.ToInt64(bytes, 0);
            u = ((u & 0xFF00FF00FF00FF00ul) >> 8) | ((u & 0x00FF00FF00FF00FFul) << 8);
            u = ((u & 0xFFFF0000FFFF0000ul) >> 16) | ((u & 0x0000FFFF0000FFFFul) << 16);
            return (long)((u >> 32) | (u << 32));
        }

        // PORTED_RVA: 0x8902f40
        private ushort GetUInt16(byte[] bytes)
        {
            ushort u = BitConverter.ToUInt16(bytes, 0);
            return (ushort)((u >> 8) | (u << 8));
        }

        // PORTED_RVA: 0x8902f64
        private uint GetUInt32(byte[] bytes)
        {
            uint u = BitConverter.ToUInt32(bytes, 0);
            u = ((u & 0xFF00FF00u) >> 8) | ((u & 0x00FF00FFu) << 8);
            return (u >> 16) | (u << 16);
        }

        // PORTED_RVA: 0x8902f84
        private double GetDouble(byte[] bytes)
        {
            ulong u = (ulong)BitConverter.ToInt64(bytes, 0);
            u = ((u & 0xFF00FF00FF00FF00ul) >> 8) | ((u & 0x00FF00FF00FF00FFul) << 8);
            u = ((u & 0xFFFF0000FFFF0000ul) >> 16) | ((u & 0x0000FFFF0000FFFFul) << 16);
            return BitConverter.Int64BitsToDouble((long)((u >> 32) | (u << 32)));
        }
    }
}

// PORTED_CLASS: Framework.Legacy.Core.Decoder.EtfDecoder
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Decoder
{
    public class EtfDecoder : Decoder
    {
        private readonly IValue _nullValue = new NullValue();
        private readonly IValue _nilValue = new ListValue(new IValue[0]);
        private readonly IValue _falseValue = new BoolValue(false);
        private readonly IValue _trueValue = new BoolValue(true);

        // PORTED_RVA: 0x88fd7a8
        public EtfDecoder()
        {
        }

        // PORTED_RVA: 0x88fc6bc
        public override IValue Decode(byte[] data)
        {
            MemoryStream stream = new MemoryStream(data);
            if (stream.ReadByte() != 131)
            {
                throw new Exception();
            }
            return Decode(stream);
        }

        // PORTED_RVA: 0x88fc780
        private IValue Decode(MemoryStream stream)
        {
            switch (stream.ReadByte())
            {
                case 70:
                    return NewFloat(stream);
                case 97:
                    return SmallInteger(stream);
                case 98:
                    return Integer(stream);
                case 100:
                    return Atom(stream);
                case 104:
                    return SmallTuple(stream);
                case 105:
                    return LargeTuple(stream);
                case 106:
                    return Nil();
                case 107:
                    return String(stream);
                case 108:
                    return List(stream);
                case 109:
                    return Binary(stream);
                case 110:
                    return SmallBig(stream);
                case 116:
                    return Map(stream);
                default:
                    throw new Exception();
            }
        }

        // PORTED_RVA: 0x88fc938
        private IValue SmallInteger(MemoryStream stream)
        {
            return new ByteValue((byte)stream.ReadByte());
        }

        // PORTED_RVA: 0x88fc9b8
        private IValue Integer(MemoryStream stream)
        {
            byte[] bytes = new byte[4];
            stream.Read(bytes, 0, bytes.Length);
            return new IntValue(GetInt32(bytes));
        }

        // PORTED_RVA: 0x88fca7c
        private IValue NewFloat(MemoryStream stream)
        {
            byte[] bytes = new byte[8];
            stream.Read(bytes, 0, bytes.Length);
            return new DoubleValue(GetDouble(bytes));
        }

        // PORTED_RVA: 0x88fcb4c
        private IValue Atom(MemoryStream stream)
        {
            ushort length = DecodeUshort(stream);
            byte[] bytes = ReadByteArray(stream, length);
            string str = Encoding.ASCII.GetString(bytes);
            if (str == "true")
            {
                return True();
            }
            if (str == "false")
            {
                return False();
            }
            if (str == "undefined")
            {
                return Null();
            }
            return new AtomValue(str);
        }

        // PORTED_RVA: 0x88fcc78
        private IValue String(MemoryStream stream)
        {
            ushort length = DecodeUshort(stream);
            byte[] bytes = ReadByteArray(stream, length);
            string str = Encoding.UTF8.GetString(bytes);
            return new StringValue(str);
        }

        // PORTED_RVA: 0x88fcd18
        private IValue Binary(MemoryStream stream)
        {
            uint length = DecodeUint(stream);
            byte[] bytes = ReadByteArray(stream, (int)length);
            return new ByteArrayValue(bytes);
        }

        // PORTED_RVA: 0x88fcd90
        private IValue SmallBig(MemoryStream stream)
        {
            byte length = (byte)stream.ReadByte();
            byte sign = (byte)stream.ReadByte();
            byte[] bytes = ReadByteArray(stream, length);
            long value = 0;
            for (int i = length - 1; i >= 0; i--)
            {
                value = (value << 8) | bytes[i];
            }
            if (sign != 0)
            {
                value = -value;
            }
            return new LongValue(value);
        }

        // PORTED_RVA: 0x88fce74
        private IValue SmallTuple(MemoryStream stream)
        {
            byte count = (byte)stream.ReadByte();
            IList<IValue> list = new List<IValue>(count);
            for (int i = 0; i < count; i++)
            {
                list.Add(Decode(stream));
            }
            return new TupleValue(list);
        }

        // PORTED_RVA: 0x88fcfe4
        private IValue LargeTuple(MemoryStream stream)
        {
            uint count = DecodeUint(stream);
            IList<IValue> list = new List<IValue>();
            for (int i = 0; i < count; i++)
            {
                list.Add(Decode(stream));
            }
            return new TupleValue(list);
        }

        // PORTED_RVA: 0x88fd148
        private IValue List(MemoryStream stream)
        {
            uint count = DecodeUint(stream);
            IList<IValue> list = new List<IValue>();
            for (int i = 0; i < count; i++)
            {
                list.Add(Decode(stream));
            }
            if (stream.ReadByte() != 106)
            {
                throw new Exception();
            }
            return new ListValue(list);
        }

        // PORTED_RVA: 0x88fd300
        private IValue Map(MemoryStream stream)
        {
            uint count = DecodeUint(stream);
            IDictionary<string, IValue> dict = new Dictionary<string, IValue>();
            for (int i = 0; i < count; i++)
            {
                IValue key = Decode(stream);
                IValue value = Decode(stream);
                dict.Add(key.AsString(), value);
            }
            return new DictionaryValue(dict);
        }

        // PORTED_RVA: 0x88fd4f8
        private int GetInt32(byte[] bytes)
        {
            uint u = (uint)BitConverter.ToInt32(bytes, 0);
            u = ((u & 0xFF00FF00u) >> 8) | ((u & 0x00FF00FFu) << 8);
            return (int)((u >> 16) | (u << 16));
        }

        // PORTED_RVA: 0x88fd518
        private double GetDouble(byte[] bytes)
        {
            ulong u = (ulong)BitConverter.ToInt64(bytes, 0);
            u = ((u & 0xFF00FF00FF00FF00ul) >> 8) | ((u & 0x00FF00FF00FF00FFul) << 8);
            u = ((u & 0xFFFF0000FFFF0000ul) >> 16) | ((u & 0x0000FFFF0000FFFFul) << 16);
            return BitConverter.Int64BitsToDouble((long)((u >> 32) | (u << 32)));
        }

        // PORTED_RVA: 0x88fd53c
        private ushort DecodeUshort(MemoryStream stream)
        {
            byte[] bytes = new byte[2];
            stream.Read(bytes, 0, bytes.Length);
            return GetUInt16(bytes);
        }

        // PORTED_RVA: 0x88fd5d0
        private byte[] ReadByteArray(MemoryStream stream, int length)
        {
            if (stream.Length - stream.Position < length)
            {
                throw new Exception();
            }
            byte[] bytes = new byte[length];
            stream.Read(bytes, 0, length);
            return bytes;
        }

        // PORTED_RVA: 0x88fd6b4
        private IValue True()
        {
            return _trueValue;
        }

        // PORTED_RVA: 0x88fd6bc
        private IValue False()
        {
            return _falseValue;
        }

        // PORTED_RVA: 0x88fd6c4
        private IValue Null()
        {
            return _nullValue;
        }

        // PORTED_RVA: 0x88fd6cc
        private IValue Nil()
        {
            return _nilValue;
        }

        // PORTED_RVA: 0x88fd6d4
        private uint DecodeUint(MemoryStream stream)
        {
            byte[] bytes = new byte[4];
            stream.Read(bytes, 0, bytes.Length);
            return GetUInt32(bytes);
        }

        // PORTED_RVA: 0x88fd764
        private ushort GetUInt16(byte[] bytes)
        {
            ushort u = BitConverter.ToUInt16(bytes, 0);
            return (ushort)((u >> 8) | (u << 8));
        }

        // PORTED_RVA: 0x88fd788
        private uint GetUInt32(byte[] bytes)
        {
            uint u = BitConverter.ToUInt32(bytes, 0);
            u = ((u & 0xFF00FF00u) >> 8) | ((u & 0x00FF00FFu) << 8);
            return (u >> 16) | (u << 16);
        }
    }
}

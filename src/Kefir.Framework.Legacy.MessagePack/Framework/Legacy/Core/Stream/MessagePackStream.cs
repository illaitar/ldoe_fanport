// PORTED_CLASS: Framework.Legacy.Core.Stream.MessagePackStream
using System;
using System.IO;
using System.Text;
using Framework.Legacy.Core.RealBits;

namespace Framework.Legacy.Core.Stream
{
    public class MessagePackStream : Stream
    {
        private readonly MemoryStream _stream = new MemoryStream();

        // PORTED_RVA: 0x89016d0
        public MessagePackStream()
        {
        }

        // PORTED_RVA: 0x89008dc
        public override void Write(bool value)
        {
            if (value)
            {
                PackTrue();
            }
            else
            {
                PackFalse();
            }
        }

        // PORTED_RVA: 0x8900914
        private void PackTrue()
        {
            _stream.WriteByte(0xC3);
        }

        // PORTED_RVA: 0x8900938
        private void PackFalse()
        {
            _stream.WriteByte(0xC2);
        }

        // PORTED_RVA: 0x890095c
        public override void Write(short value)
        {
            PackInteger(value);
        }

        // PORTED_RVA: 0x8900964
        private void PackInteger(long value)
        {
            if (value >= 0)
            {
                if (value <= 127)
                {
                    PackTinyInteger(value);
                }
                else if (value <= 255)
                {
                    PackUInt8(value);
                }
                else if (value <= 65535)
                {
                    PackUInt16(value);
                }
                else if (value <= uint.MaxValue)
                {
                    PackUInt32(value);
                }
                else
                {
                    PackUInt64(value);
                }
            }
            else if (value >= -32)
            {
                PackTinyInteger(value);
            }
            else if (value >= -128)
            {
                PackInt8(value);
            }
            else if (value >= -32768)
            {
                PackInt16(value);
            }
            else if (value >= int.MinValue)
            {
                PackInt32(value);
            }
            else
            {
                PackInt64(value);
            }
        }

        // PORTED_RVA: 0x8900a14
        public override void Write(int value)
        {
            PackInteger(value);
        }

        // PORTED_RVA: 0x8900a1c
        public override void Write(long value)
        {
            PackInteger(value);
        }

        // PORTED_RVA: 0x8900a20
        public override void Write(byte value)
        {
            PackInteger(value);
        }

        // PORTED_RVA: 0x8900a28
        public override void Write(float value)
        {
            PackReal32(value);
        }

        // PORTED_RVA: 0x8900a2c
        private void PackReal32(float value)
        {
            _stream.WriteByte(0xCA);
            Float32Bits bits = new Float32Bits(value);
            _stream.WriteByte(bits.Byte3);
            _stream.WriteByte(bits.Byte2);
            _stream.WriteByte(bits.Byte1);
            _stream.WriteByte(bits.Byte0);
        }

        // PORTED_RVA: 0x8900aec
        public override void Write(double value)
        {
            PackReal64(value);
        }

        // PORTED_RVA: 0x8900af0
        private void PackReal64(double value)
        {
            _stream.WriteByte(0xCB);
            _stream.Write(GetBigEndianBytes(value), 0, 8);
        }

        // PORTED_RVA: 0x8900b60
        public override void Write(string value)
        {
            if (value == null)
            {
                PackNil();
                return;
            }
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            if (bytes.Length < 32)
            {
                PackFixedStr(bytes);
            }
            else if (bytes.Length < 256)
            {
                PackStr8(bytes);
            }
            else if (bytes.Length <= ushort.MaxValue)
            {
                PackStr16(bytes);
            }
            else
            {
                PackStr32(bytes);
            }
        }

        // PORTED_RVA: 0x8900c14
        private void PackNil()
        {
            _stream.WriteByte(0xC0);
        }

        // PORTED_RVA: 0x8900c38
        private void PackFixedStr(byte[] value)
        {
            _stream.WriteByte((byte)(0xA0 | value.Length));
            _stream.Write(value, 0, value.Length);
        }

        // PORTED_RVA: 0x8900ca0
        private void PackStr8(byte[] value)
        {
            _stream.WriteByte(0xD9);
            _stream.WriteByte((byte)value.Length);
            _stream.Write(value, 0, value.Length);
        }

        // PORTED_RVA: 0x8900d20
        private void PackStr16(byte[] value)
        {
            _stream.WriteByte(0xDA);
            _stream.Write(GetBigEndianBytes((ushort)value.Length), 0, 2);
            _stream.Write(value, 0, value.Length);
        }

        // PORTED_RVA: 0x8900dc4
        private void PackStr32(byte[] value)
        {
            _stream.WriteByte(0xDB);
            _stream.Write(GetBigEndianBytes((uint)value.Length), 0, 4);
            _stream.Write(value, 0, value.Length);
        }

        // PORTED_RVA: 0x8900e64
        public override void Write(byte[] value)
        {
            if (value == null)
            {
                PackNil();
            }
            else if (value.Length < 256)
            {
                PackBin8(value);
            }
            else if (value.Length <= ushort.MaxValue)
            {
                PackBin16(value);
            }
            else
            {
                PackBin32(value);
            }
        }

        // PORTED_RVA: 0x8900eac
        private void PackBin8(byte[] value)
        {
            _stream.WriteByte(0xC4);
            _stream.WriteByte((byte)value.Length);
            _stream.Write(value, 0, value.Length);
        }

        // PORTED_RVA: 0x8900f2c
        private void PackBin16(byte[] value)
        {
            _stream.WriteByte(0xC5);
            _stream.Write(GetBigEndianBytes((ushort)value.Length), 0, 2);
            _stream.Write(value, 0, value.Length);
        }

        // PORTED_RVA: 0x8900fc8
        private void PackBin32(byte[] value)
        {
            _stream.WriteByte(0xC6);
            _stream.Write(GetBigEndianBytes((uint)value.Length), 0, 4);
            _stream.Write(value, 0, value.Length);
        }

        // PORTED_RVA: 0x8901068
        public override void WriteKey(string key)
        {
            Write(key);
        }

        // PORTED_RVA: 0x8901078
        public override void BeginDictionary(uint capacity)
        {
            PackMapHeade(capacity);
        }

        // PORTED_RVA: 0x890107c
        private void PackMapHeade(uint length)
        {
            if (length < 16)
            {
                _stream.WriteByte((byte)(0x80 | length));
            }
            else if (length <= ushort.MaxValue)
            {
                _stream.WriteByte(0xDE);
                _stream.Write(GetBigEndianBytes((ushort)length), 0, 2);
            }
            else
            {
                _stream.WriteByte(0xDF);
                _stream.Write(GetBigEndianBytes(length), 0, 4);
            }
        }

        // PORTED_RVA: 0x8901164
        public override void EndDictionary()
        {
        }

        // PORTED_RVA: 0x8901168
        public override void BeginList(uint capacity)
        {
            PackArrayHeader(capacity);
        }

        // PORTED_RVA: 0x890116c
        private void PackArrayHeader(uint length)
        {
            if (length < 16)
            {
                _stream.WriteByte((byte)(0x90 | length));
            }
            else if (length <= ushort.MaxValue)
            {
                _stream.WriteByte(0xDC);
                _stream.Write(GetBigEndianBytes((ushort)length), 0, 2);
            }
            else
            {
                _stream.WriteByte(0xDD);
                _stream.Write(GetBigEndianBytes(length), 0, 4);
            }
        }

        // PORTED_RVA: 0x8901258
        public override void EndList()
        {
        }

        // PORTED_RVA: 0x890125c
        public override void BeginTuple(uint capacity)
        {
            PackArrayHeader(capacity);
        }

        // PORTED_RVA: 0x8901260
        public override void EndTuple()
        {
        }

        // PORTED_RVA: 0x8901264
        public override void WriteAtom(string atom)
        {
            Write(atom);
        }

        // PORTED_RVA: 0x8901274
        public override void WriteNull()
        {
            PackNil();
        }

        // PORTED_RVA: 0x8901298
        private void PackInt64(long value)
        {
            _stream.WriteByte(0xD3);
            _stream.Write(GetBigEndianBytes(value), 0, 8);
        }

        // PORTED_RVA: 0x8901304
        private void PackInt32(long value)
        {
            _stream.WriteByte(0xD2);
            _stream.Write(GetBigEndianBytes((int)value), 0, 4);
        }

        // PORTED_RVA: 0x8901370
        private void PackInt16(long value)
        {
            _stream.WriteByte(0xD1);
            _stream.Write(GetBigEndianBytes((short)value), 0, 2);
        }

        // PORTED_RVA: 0x89013d8
        private void PackInt8(long value)
        {
            _stream.WriteByte(0xD0);
            _stream.WriteByte((byte)value);
        }

        // PORTED_RVA: 0x890142c
        private void PackTinyInteger(long value)
        {
            _stream.WriteByte((byte)value);
        }

        // PORTED_RVA: 0x890144c
        private void PackUInt64(long value)
        {
            _stream.WriteByte(0xCF);
            _stream.Write(GetBigEndianBytes(value), 0, 8);
        }

        // PORTED_RVA: 0x89014b8
        private void PackUInt32(long value)
        {
            _stream.WriteByte(0xCE);
            _stream.Write(GetBigEndianBytes((uint)value), 0, 4);
        }

        // PORTED_RVA: 0x8901524
        private void PackUInt16(long value)
        {
            _stream.WriteByte(0xCD);
            _stream.Write(GetBigEndianBytes((ushort)value), 0, 2);
        }

        // PORTED_RVA: 0x8901594
        private void PackUInt8(long value)
        {
            _stream.WriteByte(0xCC);
            _stream.WriteByte((byte)value);
        }

        // PORTED_RVA: 0x89015e8
        private byte[] GetBigEndianBytes(ushort value)
        {
            return BitConverter.GetBytes((ushort)((value >> 8) | (value << 8)));
        }

        // PORTED_RVA: 0x89015fc
        private byte[] GetBigEndianBytes(uint value)
        {
            value = ((value & 0xFF00FF00u) >> 8) | ((value & 0x00FF00FFu) << 8);
            return BitConverter.GetBytes((value >> 16) | (value << 16));
        }

        // PORTED_RVA: 0x890160c
        private byte[] GetBigEndianBytes(long value)
        {
            ulong u = (ulong)value;
            u = ((u & 0xFF00FF00FF00FF00ul) >> 8) | ((u & 0x00FF00FF00FF00FFul) << 8);
            u = ((u & 0xFFFF0000FFFF0000ul) >> 16) | ((u & 0x0000FFFF0000FFFFul) << 16);
            return BitConverter.GetBytes((long)((u >> 32) | (u << 32)));
        }

        // PORTED_RVA: 0x890161c
        private byte[] GetBigEndianBytes(short value)
        {
            return new byte[]
            {
                (byte)(value >> 8),
                (byte)value
            };
        }

        // PORTED_RVA: 0x8901690
        private byte[] GetBigEndianBytes(int value)
        {
            uint u = (uint)value;
            u = ((u & 0xFF00FF00u) >> 8) | ((u & 0x00FF00FFu) << 8);
            return BitConverter.GetBytes((int)((u >> 16) | (u << 16)));
        }

        // PORTED_RVA: 0x89016a0
        private byte[] GetBigEndianBytes(double value)
        {
            ulong u = (ulong)BitConverter.DoubleToInt64Bits(value);
            u = ((u & 0xFF00FF00FF00FF00ul) >> 8) | ((u & 0x00FF00FF00FF00FFul) << 8);
            u = ((u & 0xFFFF0000FFFF0000ul) >> 16) | ((u & 0x0000FFFF0000FFFFul) << 16);
            return BitConverter.GetBytes((long)((u >> 32) | (u << 32)));
        }

        // PORTED_RVA: 0x89016b0
        public override byte[] ToArray()
        {
            return _stream.ToArray();
        }
    }
}

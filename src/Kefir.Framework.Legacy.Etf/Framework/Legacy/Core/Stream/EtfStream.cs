// PORTED_CLASS: Framework.Legacy.Core.Stream.EtfStream
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Framework.Legacy.Core.Stream
{
    public class EtfStream : Stream
    {
        private readonly MemoryStream _stream = new MemoryStream();

        // PORTED_RVA: 0x88fbb24
        public EtfStream()
        {
            _stream.WriteByte(131);
        }

        // PORTED_RVA: 0x88fbbb4
        public override void Write(bool value)
        {
            EncodeAtom(value ? "true" : "false");
        }

        // PORTED_RVA: 0x88fbc24
        private void EncodeAtom(string value)
        {
            _stream.WriteByte(100);
            byte[] bytes = Encoding.ASCII.GetBytes(value);
            if (bytes.Length > ushort.MaxValue)
            {
                throw new Exception();
            }
            byte[] lengthBytes = GetBigEndianBytes((ushort)bytes.Length);
            _stream.Write(lengthBytes, 0, lengthBytes.Length);
            _stream.Write(bytes, 0, bytes.Length);
        }

        // PORTED_RVA: 0x88fbd20
        public override void Write(byte value)
        {
            EncodeSmallInteger(value);
        }

        // PORTED_RVA: 0x88fbd28
        private void EncodeSmallInteger(long value)
        {
            _stream.WriteByte(97);
            _stream.WriteByte((byte)value);
        }

        // PORTED_RVA: 0x88fbd7c
        public override void Write(short value)
        {
            WriteInteger(value);
        }

        // PORTED_RVA: 0x88fbd84
        private void WriteInteger(int value)
        {
            if (value >= 0 && value <= 255)
            {
                EncodeSmallInteger(value);
            }
            else
            {
                EncodeInteger(value);
            }
        }

        // PORTED_RVA: 0x88fbd9c
        public override void Write(int value)
        {
            WriteInteger(value);
        }

        // PORTED_RVA: 0x88fbda0
        public override void Write(long value)
        {
            if (value >= 0 && value <= 255)
            {
                EncodeSmallInteger(value);
            }
            else if (value >= int.MinValue && value <= int.MaxValue)
            {
                EncodeInteger(value);
            }
            else
            {
                EncodeBig(value);
            }
        }

        // PORTED_RVA: 0x88fbdbc
        private void EncodeInteger(long value)
        {
            _stream.WriteByte(98);
            byte[] bytes = GetBigEndianBytes((int)value);
            _stream.Write(bytes, 0, bytes.Length);
        }

        // PORTED_RVA: 0x88fbe28
        private void EncodeBig(long value)
        {
            long abs = value < 0 ? -value : value;
            IList<byte> digits = new List<byte>();
            while (abs > 0)
            {
                digits.Add((byte)abs);
                abs >>= 8;
            }
            _stream.WriteByte(110);
            _stream.WriteByte((byte)digits.Count);
            _stream.WriteByte((byte)(value < 0 ? 1 : 0));
            _stream.Write(digits.ToArray(), 0, digits.Count);
        }

        // PORTED_RVA: 0x88fc090
        public override void Write(float value)
        {
            EncodeFloat(value);
        }

        // PORTED_RVA: 0x88fc098
        private void EncodeFloat(double value)
        {
            _stream.WriteByte(70);
            byte[] bytes = GetBigEndianBytes(value);
            _stream.Write(bytes, 0, bytes.Length);
        }

        // PORTED_RVA: 0x88fc108
        public override void Write(double value)
        {
            EncodeFloat(value);
        }

        // PORTED_RVA: 0x88fc10c
        public override void Write(string value)
        {
            if (value == null)
            {
                EncodeUndefined();
            }
            else
            {
                EncodeString(value);
            }
        }

        // PORTED_RVA: 0x88fc118
        private void EncodeUndefined()
        {
            EncodeAtom("undefined");
        }

        // PORTED_RVA: 0x88fc160
        private void EncodeString(string value)
        {
            _stream.WriteByte(107);
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            if (bytes.Length > ushort.MaxValue)
            {
                throw new Exception();
            }
            byte[] lengthBytes = GetBigEndianBytes((ushort)bytes.Length);
            _stream.Write(lengthBytes, 0, lengthBytes.Length);
            _stream.Write(bytes, 0, bytes.Length);
        }

        // PORTED_RVA: 0x88fc25c
        public override void Write(byte[] value)
        {
            if (value == null)
            {
                EncodeUndefined();
            }
            else
            {
                EncodeBinary(value);
            }
        }

        // PORTED_RVA: 0x88fc268
        private void EncodeBinary(byte[] value)
        {
            _stream.WriteByte(109);
            byte[] lengthBytes = GetBigEndianBytes((uint)value.Length);
            _stream.Write(lengthBytes, 0, lengthBytes.Length);
            _stream.Write(value, 0, value.Length);
        }

        // PORTED_RVA: 0x88fc300
        public override void WriteKey(string key)
        {
            EncodeString(key);
        }

        // PORTED_RVA: 0x88fc304
        public override void BeginDictionary(uint capacity)
        {
            EncodeMapHeader(capacity);
        }

        // PORTED_RVA: 0x88fc308
        private void EncodeMapHeader(uint capacity)
        {
            _stream.WriteByte(116);
            byte[] lengthBytes = GetBigEndianBytes(capacity);
            _stream.Write(lengthBytes, 0, lengthBytes.Length);
        }

        // PORTED_RVA: 0x88fc374
        public override void EndDictionary()
        {
        }

        // PORTED_RVA: 0x88fc378
        public override void BeginList(uint capacity)
        {
            if (capacity != 0)
            {
                EncodeListHeader(capacity);
            }
        }

        // PORTED_RVA: 0x88fc384
        private void EncodeListHeader(uint capacity)
        {
            _stream.WriteByte(108);
            byte[] lengthBytes = GetBigEndianBytes(capacity);
            _stream.Write(lengthBytes, 0, lengthBytes.Length);
        }

        // PORTED_RVA: 0x88fc3f0
        public override void EndList()
        {
            EncodeNil();
        }

        // PORTED_RVA: 0x88fc414
        private void EncodeNil()
        {
            _stream.WriteByte(106);
        }

        // PORTED_RVA: 0x88fc438
        public override void BeginTuple(uint capacity)
        {
            if (capacity <= 255)
            {
                EncodeSmallTupleHeader(capacity);
            }
            else
            {
                EncodeBigTupleHeader(capacity);
            }
        }

        // PORTED_RVA: 0x88fc448
        private void EncodeSmallTupleHeader(uint capacity)
        {
            _stream.WriteByte(104);
            _stream.WriteByte((byte)capacity);
        }

        // PORTED_RVA: 0x88fc49c
        private void EncodeBigTupleHeader(uint capacity)
        {
            _stream.WriteByte(105);
            byte[] lengthBytes = GetBigEndianBytes(capacity);
            _stream.Write(lengthBytes, 0, lengthBytes.Length);
        }

        // PORTED_RVA: 0x88fc508
        public override void EndTuple()
        {
        }

        // PORTED_RVA: 0x88fc50c
        public override void WriteAtom(string atom)
        {
            EncodeAtom(atom);
        }

        // PORTED_RVA: 0x88fc510
        public override void WriteNull()
        {
            EncodeUndefined();
        }

        // PORTED_RVA: 0x88fc514
        public override byte[] ToArray()
        {
            return _stream.ToArray();
        }

        // PORTED_RVA: 0x88fc534
        private byte[] GetBigEndianBytes(ushort value)
        {
            return BitConverter.GetBytes((ushort)((value >> 8) | (value << 8)));
        }

        // PORTED_RVA: 0x88fc548
        private byte[] GetBigEndianBytes(int value)
        {
            uint u = (uint)value;
            u = ((u & 0xFF00FF00u) >> 8) | ((u & 0x00FF00FFu) << 8);
            return BitConverter.GetBytes((int)((u >> 16) | (u << 16)));
        }

        // PORTED_RVA: 0x88fc558
        private byte[] GetBigEndianBytes(uint value)
        {
            value = ((value & 0xFF00FF00u) >> 8) | ((value & 0x00FF00FFu) << 8);
            return BitConverter.GetBytes((value >> 16) | (value << 16));
        }

        // PORTED_RVA: 0x88fc568
        private byte[] GetBigEndianBytes(double value)
        {
            ulong u = (ulong)BitConverter.DoubleToInt64Bits(value);
            u = ((u & 0xFF00FF00FF00FF00ul) >> 8) | ((u & 0x00FF00FF00FF00FFul) << 8);
            u = ((u & 0xFFFF0000FFFF0000ul) >> 16) | ((u & 0x0000FFFF0000FFFFul) << 16);
            return BitConverter.GetBytes((long)((u >> 32) | (u << 32)));
        }
    }
}

// PORTED_CLASS: Framework.Legacy.Core.BinaryStream.BinaryWriteStream
using System;
using System.Text;
using Framework.Legacy.Core.RealBits;

namespace Framework.Legacy.Core.BinaryStream
{
    public class BinaryWriteStream : IBinaryWriteStream
    {
        private byte[] _buffer;
        private int _curBitsBufferBytePos;
        private int _curBytePos;
        private int _curBitPos;
        private ulong _bitsBuffer;

        // PORTED_RVA: 0x88f2a78
        public BinaryWriteStream(int capacity = 2048)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException("capacity");
            }

            _buffer = new byte[capacity];
        }

        // PORTED_RVA: 0x88f2b30
        public void WriteBool(bool value)
        {
            WriteInternal(value ? 1UL : 0UL, 1);
        }

        // PORTED_RVA: 0x88f2c08
        public void WriteByte(byte value)
        {
            WriteInternal(value, 8);
        }

        // PORTED_RVA: 0x88f2c14
        public void WriteShort(short value)
        {
            WriteInternal((ushort)value, 16);
        }

        // PORTED_RVA: 0x88f2c20
        public void WriteInt(int value, int minValue, int maxValue)
        {
            if (maxValue <= minValue)
            {
                throw new ArgumentException(string.Format("Invalid range values: min ({0}) max ({1})", minValue, maxValue));
            }

            if (value < minValue || value > maxValue)
            {
                throw new ArgumentOutOfRangeException("value");
            }

            byte bitCount = BinaryStreamUtil.BitSize((uint)(maxValue - minValue));
            WriteInternal((uint)(value - minValue), bitCount);
        }

        // PORTED_RVA: 0x88f2d88
        public void WriteInt(int value)
        {
            WriteInternal((uint)value, 32);
        }

        // PORTED_RVA: 0x88f2d94
        public void WriteLong(long value)
        {
            WriteInternal((ulong)value, 64);
        }

        // PORTED_RVA: 0x88f2d9c
        public void WriteFloat(float value)
        {
            WriteInternal(new Float32Bits(value).UIntValue, 32);
        }

        // PORTED_RVA: 0x88f2da8
        public void WriteDouble(double value)
        {
            WriteInternal(new Double64Bits(value).ULongValue, 64);
        }

        // PORTED_RVA: 0x88f2db4
        public void WriteByteArray(byte[] value, int maxLength)
        {
            if (maxLength <= 0)
            {
                throw new ArgumentOutOfRangeException("maxLength");
            }

            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            if (value.Length > maxLength)
            {
                throw new ArgumentOutOfRangeException("value");
            }

            byte bitCount = BinaryStreamUtil.BitSize((uint)maxLength);
            WriteInternal((ulong)value.Length, bitCount);
            int writePos = MaxIntFast(_curBytePos, _curBitsBufferBytePos + 8);
            int newBytePos = writePos + value.Length;
            EnsureBufferSpace(newBytePos);
            Buffer.BlockCopy(value, 0, _buffer, writePos, value.Length);
            _curBytePos = newBytePos;
        }

        // PORTED_RVA: 0x88f2fb4
        public void WriteByteArray(byte[] value)
        {
            WriteByteArray(value, int.MaxValue);
        }

        // PORTED_RVA: 0x88f2fbc
        public void WriteString(string value, int maxLength)
        {
            if (maxLength < 1 || maxLength > int.MaxValue / 4)
            {
                throw new ArgumentOutOfRangeException("maxLength");
            }

            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            if (value.Length > maxLength)
            {
                throw new ArgumentOutOfRangeException("value");
            }

            Encoding encoding = BinaryStreamUtil.StringEncoding;
            byte bitCount = BinaryStreamUtil.BitSize((uint)(maxLength * 4));
            int byteCount = encoding.GetByteCount(value);
            WriteInternal((ulong)byteCount, bitCount);
            int writePos = MaxIntFast(_curBytePos, _curBitsBufferBytePos + 8);
            int newBytePos = writePos + byteCount;
            EnsureBufferSpace(newBytePos);
            encoding.GetBytes(value, 0, value.Length, _buffer, writePos);
            _curBytePos = newBytePos;
        }

        // PORTED_RVA: 0x88f3170
        public void WriteString(string value)
        {
            WriteString(value, int.MaxValue / 4);
        }

        // PORTED_RVA: 0x88f3178
        public byte[] ToArray()
        {
            _bitsBuffer &= BinaryStreamUtil.GetMask(_curBitPos);
            int bitsByteCount = _curBitPos > 0 ? (_curBitPos >> 3) + (((_curBitPos & 7) + 7) >> 3) : 0;
            if (_curBitsBufferBytePos < _curBytePos)
            {
                byte[] result = new byte[_curBytePos];
                Buffer.BlockCopy(_buffer, 0, result, 0, _curBitsBufferBytePos);
                for (int i = 0; i < bitsByteCount; i++)
                {
                    result[_curBitsBufferBytePos + i] = (byte)(_bitsBuffer >> (i * 8));
                }

                Buffer.BlockCopy(_buffer, _curBitsBufferBytePos + 8, result, _curBitsBufferBytePos + 8, _curBytePos - (_curBitsBufferBytePos + 8));
                return result;
            }
            else
            {
                byte[] result = new byte[_curBitsBufferBytePos + bitsByteCount];
                Buffer.BlockCopy(_buffer, 0, result, 0, _curBitsBufferBytePos);
                for (int i = 0; i < bitsByteCount; i++)
                {
                    result[_curBitsBufferBytePos + i] = (byte)(_bitsBuffer >> (i * 8));
                }

                return result;
            }
        }

        // PORTED_RVA: 0x88f2b48
        private void WriteInternal(ulong value, byte bitCount)
        {
            int remaining = 64 - _curBitPos;
            if (bitCount <= remaining)
            {
                _bitsBuffer |= value << _curBitPos;
                _curBitPos += bitCount;
            }
            else
            {
                _bitsBuffer |= (value << _curBitPos) * (ulong)BinaryStreamUtil.SignFast_0_1(remaining);
                WriteBitsBufferToStreamBuffer();
                _bitsBuffer = value >> remaining;
                _curBitPos = bitCount - remaining;
            }
        }

        // PORTED_RVA: 0x88f3374
        private void WriteBitsBufferToStreamBuffer()
        {
            EnsureBufferSpace(_curBitsBufferBytePos + 8);
            _buffer[_curBitsBufferBytePos++] = (byte)_bitsBuffer;
            _buffer[_curBitsBufferBytePos++] = (byte)(_bitsBuffer >> 8);
            _buffer[_curBitsBufferBytePos++] = (byte)(_bitsBuffer >> 16);
            _buffer[_curBitsBufferBytePos++] = (byte)(_bitsBuffer >> 24);
            _buffer[_curBitsBufferBytePos++] = (byte)(_bitsBuffer >> 32);
            _buffer[_curBitsBufferBytePos++] = (byte)(_bitsBuffer >> 40);
            _buffer[_curBitsBufferBytePos++] = (byte)(_bitsBuffer >> 48);
            _buffer[_curBitsBufferBytePos++] = (byte)(_bitsBuffer >> 56);
            int pos = MaxIntFast(_curBitsBufferBytePos, _curBytePos);
            _curBitsBufferBytePos = pos;
            _curBytePos = pos;
        }

        // PORTED_RVA: 0x88f2f28
        private static int MaxIntFast(int x, int y)
        {
            return x - ((x - y) & ((x - y) >> 31));
        }

        // PORTED_RVA: 0x88f2f38
        private void EnsureBufferSpace(int amount)
        {
            if (amount <= _buffer.Length)
            {
                return;
            }

            int newSize = _buffer.Length * 2;
            if (newSize <= amount)
            {
                newSize = amount;
            }

            Array.Resize(ref _buffer, newSize);
        }
    }
}

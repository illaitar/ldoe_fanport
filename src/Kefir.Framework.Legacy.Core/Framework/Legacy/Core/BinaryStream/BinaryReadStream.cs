// PORTED_CLASS: Framework.Legacy.Core.BinaryStream.BinaryReadStream
using System;
using System.Text;
using Framework.Legacy.Core.RealBits;

namespace Framework.Legacy.Core.BinaryStream
{
    public class BinaryReadStream : IBinaryReadStream
    {
        private readonly byte[] _buffer;
        private int _curBytePos;
        private int _remainingSpaceInBitsBuffer = 64;
        private ulong _bitsBuffer;
        private bool _isReadError;

        // PORTED_RVA: 0x88f1f60
        public BinaryReadStream(byte[] array)
        {
            _buffer = array;
            FillBitsBuffer();
        }

        // PORTED_RVA: 0x88f1fcc
        public bool TryReadBits(out ulong value, byte bitCount)
        {
            if (_isReadError)
            {
                value = 0UL;
                return false;
            }

            if (bitCount < 1 || bitCount > 64)
            {
                throw new ArgumentOutOfRangeException("bitCount");
            }

            value = ReadInternal(bitCount);
            return true;
        }

        // PORTED_RVA: 0x88f2154
        public bool TryReadBool(out bool value)
        {
            if (_isReadError)
            {
                value = false;
                return false;
            }

            value = ReadInternal(1) == 1UL;
            return true;
        }

        // PORTED_RVA: 0x88f2198
        public bool TryReadByte(out byte value)
        {
            if (_isReadError)
            {
                value = 0;
                return false;
            }

            value = (byte)ReadInternal(8);
            return true;
        }

        // PORTED_RVA: 0x88f21d8
        public bool TryReadShort(out short value)
        {
            if (_isReadError)
            {
                value = 0;
                return false;
            }

            value = (short)ReadInternal(16);
            return true;
        }

        // PORTED_RVA: 0x88f2218
        public bool TryReadInt(out int value, int minValue, int maxValue)
        {
            if (_isReadError)
            {
                value = 0;
                return false;
            }

            if (maxValue <= minValue)
            {
                throw new ArgumentException(string.Format("Invalid range values: min ({0}) max ({1})", minValue, maxValue));
            }

            byte bitCount = BinaryStreamUtil.BitSize((uint)(maxValue - minValue));
            value = (int)ReadInternal(bitCount) + minValue;
            return true;
        }

        // PORTED_RVA: 0x88f23fc
        public bool TryReadInt(out int value)
        {
            if (_isReadError)
            {
                value = 0;
                return false;
            }

            value = (int)ReadInternal(32);
            return true;
        }

        // PORTED_RVA: 0x88f243c
        public bool TryReadLong(out long value)
        {
            if (_isReadError)
            {
                value = 0L;
                return false;
            }

            value = (long)ReadInternal(64);
            return true;
        }

        // PORTED_RVA: 0x88f247c
        public bool TryReadFloat(out float value)
        {
            if (_isReadError)
            {
                value = 0f;
                return false;
            }

            value = new Float32Bits((uint)ReadInternal(32)).Value;
            return true;
        }

        // PORTED_RVA: 0x88f24bc
        public bool TryReadDouble(out double value)
        {
            if (_isReadError)
            {
                value = 0.0;
                return false;
            }

            value = new Double64Bits(ReadInternal(64)).Value;
            return true;
        }

        // PORTED_RVA: 0x88f24fc
        public bool TryReadByteArray(out byte[] value, int maxLength)
        {
            if (_isReadError)
            {
                value = null;
                return false;
            }

            if (maxLength <= 0)
            {
                throw new ArgumentOutOfRangeException("maxLength");
            }

            byte bitCount = BinaryStreamUtil.BitSize((uint)maxLength);
            uint length = (uint)ReadInternal(bitCount);
            if ((long)length > (long)(_buffer.Length - _curBytePos))
            {
                _isReadError = true;
                value = null;
                return false;
            }

            value = new byte[length];
            Buffer.BlockCopy(_buffer, _curBytePos, value, 0, (int)length);
            _curBytePos += (int)length;
            return true;
        }

        // PORTED_RVA: 0x88f266c
        public bool TryReadByteArray(out byte[] value)
        {
            return TryReadByteArray(out value, int.MaxValue);
        }

        // PORTED_RVA: 0x88f2674
        public bool TryReadString(out string value, int maxLength)
        {
            if (_isReadError)
            {
                value = null;
                return false;
            }

            if (maxLength < 1 || maxLength > int.MaxValue / 4)
            {
                throw new ArgumentOutOfRangeException("maxLength");
            }

            Encoding encoding = BinaryStreamUtil.StringEncoding;
            byte bitCount = BinaryStreamUtil.BitSize((uint)(maxLength * 4));
            uint byteLength = (uint)ReadInternal(bitCount);
            if ((long)byteLength > (long)(_buffer.Length - _curBytePos))
            {
                _isReadError = true;
                value = null;
                return false;
            }

            value = encoding.GetString(_buffer, _curBytePos, (int)byteLength);
            _curBytePos += (int)byteLength;
            return true;
        }

        // PORTED_RVA: 0x88f27d8
        public bool TryReadString(out string value)
        {
            return TryReadString(out value, int.MaxValue / 4);
        }

        // PORTED_RVA: 0x88f1fa0
        private void FillBitsBuffer()
        {
            if (_curBytePos + 8 <= _buffer.Length)
            {
                FillBitsBufferFull();
            }
            else
            {
                FillBitsBufferPart();
            }
        }

        // PORTED_RVA: 0x88f27e0
        private void FillBitsBufferFull()
        {
            _bitsBuffer = (ulong)_buffer[_curBytePos++];
            _bitsBuffer |= (ulong)_buffer[_curBytePos++] << 8;
            _bitsBuffer |= (ulong)_buffer[_curBytePos++] << 16;
            _bitsBuffer |= (ulong)_buffer[_curBytePos++] << 24;
            _bitsBuffer |= (ulong)_buffer[_curBytePos++] << 32;
            _bitsBuffer |= (ulong)_buffer[_curBytePos++] << 40;
            _bitsBuffer |= (ulong)_buffer[_curBytePos++] << 48;
            _bitsBuffer |= (ulong)_buffer[_curBytePos++] << 56;
        }

        // PORTED_RVA: 0x88f2900
        private void FillBitsBufferPart()
        {
            if (_curBytePos == _buffer.Length)
            {
                _isReadError = true;
            }

            _bitsBuffer = 0UL;
            int shift = 0;
            while (_curBytePos < _buffer.Length)
            {
                _bitsBuffer |= (ulong)_buffer[_curBytePos++] << shift;
                shift += 8;
            }
        }

        // PORTED_RVA: 0x88f2064
        private ulong ReadInternal(byte bitCount)
        {
            ulong result = _bitsBuffer;
            if (_remainingSpaceInBitsBuffer < bitCount)
            {
                ulong low = (ulong)BinaryStreamUtil.SignFast_0_1(_remainingSpaceInBitsBuffer) * result;
                FillBitsBuffer();
                int remaining = bitCount - _remainingSpaceInBitsBuffer;
                result = (_bitsBuffer << _remainingSpaceInBitsBuffer) | low;
                _bitsBuffer >>= remaining;
                _remainingSpaceInBitsBuffer = 64 - remaining;
            }
            else
            {
                _bitsBuffer = result >> bitCount;
                _remainingSpaceInBitsBuffer -= bitCount;
            }

            return result & BinaryStreamUtil.GetMask(bitCount);
        }
    }
}

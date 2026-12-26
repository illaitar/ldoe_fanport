using System;
using System.IO;

namespace Assets.Core.Manager
{
    public sealed class ReadOnlyBufferedStream : Stream
    {
        private const int _DefaultBufferSize = 4096;
        private Stream _stream;
        private byte[] _buffer;
        private readonly int _bufferSize;
        private int _readPos;
        private int _readLen;

        internal Stream UnderlyingStream => _stream;
        internal int BufferSize => _bufferSize;
        public override bool CanRead => _stream != null && _stream.CanRead;
        public override bool CanWrite => false;
        public override bool CanSeek => false;

        public override long Length
        {
            get { throw new NotSupportedException(); }
        }

        public override long Position
        {
            get { throw new NotSupportedException(); }
            set { throw new NotSupportedException(); }
        }

        private ReadOnlyBufferedStream()
        {
        }

        public ReadOnlyBufferedStream(Stream stream)
            : this(stream, _DefaultBufferSize)
        {
        }

        public ReadOnlyBufferedStream(Stream stream, int bufferSize)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }
            if (bufferSize <= 0)
            {
                throw new ArgumentOutOfRangeException("bufferSize", "bufferSize must be greater than zero.");
            }
            if (stream is FileStream)
            {
                throw new Exception("FileStream is buffered - don't wrap it in a ReadOnlyBufferedStream");
            }
            if (stream is MemoryStream)
            {
                throw new Exception("MemoryStream shouldn't be wrapped in a ReadOnlyBufferedStream!");
            }
            if (stream is ReadOnlyBufferedStream)
            {
                throw new Exception("ReadOnlyBufferedStream shouldn't be wrapped in another ReadOnlyBufferedStream!");
            }
            _stream = stream;
            _bufferSize = bufferSize;
            if (!_stream.CanRead && !_stream.CanWrite)
            {
                throw new ObjectDisposedException(null, "Cannot access a closed Stream.");
            }
        }

        private void EnsureBufferAllocated()
        {
            if (_buffer == null)
            {
                _buffer = new byte[_bufferSize];
            }
        }

        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && _stream != null)
                {
                    Flush();
                    _stream.Dispose();
                }
            }
            finally
            {
                _stream = null;
                _buffer = null;
                base.Dispose(disposing);
            }
        }

        public override void Flush()
        {
        }

        private int ReadFromBuffer(byte[] array, int offset, int count)
        {
            int readBytes = _readLen - _readPos;
            if (readBytes == 0)
            {
                return 0;
            }
            if (readBytes > count)
            {
                readBytes = count;
            }
            Buffer.BlockCopy(_buffer, _readPos, array, offset, readBytes);
            _readPos += readBytes;
            return readBytes;
        }

        private int ReadFromBuffer(byte[] array, int offset, int count, out Exception error)
        {
            try
            {
                error = null;
                return ReadFromBuffer(array, offset, count);
            }
            catch (Exception ex)
            {
                error = ex;
                return 0;
            }
        }

        public override int Read(byte[] array, int offset, int count)
        {
            if (array == null)
            {
                throw new ArgumentNullException("array", "Buffer cannot be null.");
            }
            if (offset < 0)
            {
                throw new ArgumentOutOfRangeException("offset", "Non-negative number required.");
            }
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException("count", "Non-negative number required.");
            }
            if (array.Length - offset < count)
            {
                throw new ArgumentException("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection.");
            }

            int n = ReadFromBuffer(array, offset, count);
            if (n == count)
            {
                return n;
            }

            int alreadySatisfied = n;
            if (n > 0)
            {
                count -= n;
                offset += n;
            }

            _readPos = 0;
            _readLen = 0;

            if (count >= _bufferSize)
            {
                return _stream.Read(array, offset, count) + alreadySatisfied;
            }

            EnsureBufferAllocated();
            _readLen = _stream.Read(_buffer, 0, _bufferSize);
            return ReadFromBuffer(array, offset, count) + alreadySatisfied;
        }

        public override int ReadByte()
        {
            if (_readPos == _readLen)
            {
                EnsureBufferAllocated();
                _readLen = _stream.Read(_buffer, 0, _bufferSize);
                _readPos = 0;
            }
            if (_readPos == _readLen)
            {
                return -1;
            }
            return _buffer[_readPos++];
        }

        public override void Write(byte[] array, int offset, int count)
        {
            throw new NotSupportedException();
        }

        public override void WriteByte(byte value)
        {
            throw new NotSupportedException();
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new NotSupportedException();
        }

        public override void SetLength(long value)
        {
            throw new NotSupportedException();
        }
    }
}

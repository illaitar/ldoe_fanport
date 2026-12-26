// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Helpers.ReferencesDiskCacheBuilder

using System;
using System.Buffers;
using System.IO;
using System.IO.Compression;
using System.Text;
using Assets.Core.Manager;

namespace Client.Models.References.ReferencesLoaders.Helpers
{
    public static class ReferencesDiskCacheBuilder
    {
        private sealed class XorReadStream : Stream
        {
            private readonly Stream _inner;
            private readonly byte _key;
            private readonly bool _leaveOpen;

            // PORTED_RVA: 0x4c5db14
            public override bool CanRead => _inner.CanRead;

            // PORTED_RVA: 0x4c5db30
            public override bool CanSeek => _inner.CanSeek;

            // PORTED_RVA: 0x4c5db4c
            public override bool CanWrite => false;

            // PORTED_RVA: 0x4c5db54
            public override long Length => _inner.Length;

            public override long Position
            {
                // PORTED_RVA: 0x4c5db70
                get => _inner.Position;
                // PORTED_RVA: 0x4c5db8c
                set => _inner.Position = value;
            }

            // PORTED_RVA: 0x4c5da2c
            public XorReadStream(Stream inner, int key, bool leaveOpen)
            {
                _inner = inner ?? throw new ArgumentNullException("inner");
                _key = (byte)key;
                _leaveOpen = leaveOpen;
            }

            // PORTED_RVA: 0x4c5dbac
            public override int Read(byte[] buffer, int offset, int count)
            {
                int read = _inner.Read(buffer, offset, count);
                for (int i = offset; i < offset + read; i++)
                {
                    buffer[i] ^= _key;
                }
                return read;
            }

            // PORTED_RVA: 0x4c5dc3c
            public override int ReadByte()
            {
                int b = _inner.ReadByte();
                return b < 0 ? b : (b ^ _key);
            }

            // PORTED_RVA: 0x4c5dc78
            public override void Flush()
            {
            }

            // PORTED_RVA: 0x4c5dc7c
            public override long Seek(long offset, SeekOrigin origin)
            {
                return _inner.Seek(offset, origin);
            }

            // PORTED_RVA: 0x4c5dc9c
            public override void SetLength(long value)
            {
                _inner.SetLength(value);
            }

            // PORTED_RVA: 0x4c5dcbc
            public override void Write(byte[] buffer, int offset, int count)
            {
                throw new NotSupportedException();
            }

            // PORTED_RVA: 0x4c5dcf4
            protected override void Dispose(bool disposing)
            {
                if (disposing && !_leaveOpen)
                {
                    _inner.Dispose();
                }
                base.Dispose(disposing);
            }
        }

        private const int XorKey = 1379;
        private const int CopyBufferSize = 131072;
        private const int DataFileBufferSize = 65536;
        private const int IndexFileBufferSize = 32768;

        // PORTED_RVA: 0x4c5ce98
        public static void Build(byte[] encryptedBytes, string decompressedPath, string indexPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(decompressedPath));
            using (Stream payloadStream = OpenPayloadStream(encryptedBytes))
            using (GZipStream gzipStream = new GZipStream(payloadStream, CompressionMode.Decompress))
            using (ReadOnlyBufferedStream bufferedStream = new ReadOnlyBufferedStream(gzipStream, CopyBufferSize))
            using (BinaryReader br = new BinaryReader(bufferedStream, Encoding.UTF8, true))
            {
                if (br.ReadInt32() != 0x52465031)
                {
                    throw new InvalidDataException("Unsupported references payload format.");
                }
                int indexLength = br.ReadInt32();
                long dataLength = br.ReadInt64();
                if (indexLength < 0 || dataLength < 0)
                {
                    throw new InvalidDataException("Invalid packed references header.");
                }
                using (FileStream indexFs = new FileStream(indexPath, FileMode.Create, FileAccess.Write, FileShare.Read, IndexFileBufferSize, FileOptions.SequentialScan))
                {
                    CopyExact(bufferedStream, indexFs, indexLength);
                    indexFs.Flush();
                }
                using (FileStream dataFs = new FileStream(decompressedPath, FileMode.Create, FileAccess.Write, FileShare.Read, DataFileBufferSize, FileOptions.SequentialScan))
                {
                    CopyExact(bufferedStream, dataFs, dataLength);
                    dataFs.Flush();
                }
            }
        }

        // PORTED_RVA: 0x4c5d798
        private static void CopyExact(Stream source, Stream destination, long length)
        {
            if (length <= 0)
            {
                return;
            }
            byte[] buffer = ArrayPool<byte>.Shared.Rent((int)Math.Min(length, CopyBufferSize));
            try
            {
                while (length > 0)
                {
                    int toRead = (int)Math.Min(length, buffer.Length);
                    int read = source.Read(buffer, 0, toRead);
                    if (read <= 0)
                    {
                        throw new EndOfStreamException("Unexpected end of stream while unpacking references.");
                    }
                    destination.Write(buffer, 0, read);
                    length -= read;
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer, false);
            }
        }

        // PORTED_RVA: 0x4c5d66c
        private static Stream OpenPayloadStream(byte[] encryptedBytes)
        {
            if (encryptedBytes.Length > 2)
            {
                bool isXor;
                if (encryptedBytes[0] == unchecked((byte)(0x1f ^ XorKey)) && encryptedBytes[1] == unchecked((byte)(0x8b ^ XorKey)))
                {
                    isXor = true;
                }
                else if (encryptedBytes[0] == 0x1f && encryptedBytes[1] == 0x8b)
                {
                    isXor = false;
                }
                else
                {
                    throw new InvalidDataException("References payload is not gzip (after XOR check).");
                }

                MemoryStream ms = new MemoryStream(encryptedBytes, false);
                return isXor ? (Stream)new XorReadStream(ms, XorKey, false) : ms;
            }
            throw new InvalidDataException("References payload is not gzip (after XOR check).");
        }
    }
}

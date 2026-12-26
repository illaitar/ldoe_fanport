using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Extensions;
using fastJSON;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Manager
{
    public static class DataUtility
    {
        private sealed class IndexCollections
        {
            public string[] Strings;
        }

        public const int ReferencesPackedMagic = 1380339761;

        private static readonly HashSet<string> LazyIndexedTopLevelKeys = new HashSet<string>(StringComparer.Ordinal)
        {
            "locations",
            "behaviours",
            "behaviour_tree_nodes",
            "external_behaviour_nodes",
            "behaviour_tree_conditions"
        };

        public static string GetMd5Hash(byte[] data)
        {
            using (MD5 md5 = MD5.Create())
            {
                return BitConverter.ToString(md5.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
            }
        }

        public static IDictionary<string, object> GetSourceReferences(byte[] bytes)
        {
            byte[] copy = (byte[])bytes.Clone();
            if (copy.Length < 3 || copy[0] != 0x1f || copy[1] != 0x8b)
            {
                XorBytes(1379, copy);
                if (copy.Length < 3 || copy[0] != 0x1f || copy[1] != 0x8b)
                {
                    throw new InvalidDataException("References payload is not gzip (after XOR check).");
                }
            }

            using (MemoryStream ms = new MemoryStream(copy, false))
            using (GZipStream gz = new GZipStream(ms, CompressionMode.Decompress))
            using (ReadOnlyBufferedStream buffered = new ReadOnlyBufferedStream(gz, 65536))
            using (BinaryReader br = new BinaryReader(buffered, Encoding.UTF8, true))
            {
                int magic = br.ReadInt32();
                if (magic != ReferencesPackedMagic)
                {
                    throw new InvalidDataException("Unsupported references payload format.");
                }

                int indexSize = br.ReadInt32();
                long rawSize = br.ReadInt64();
                if (indexSize < 0 || rawSize < 0)
                {
                    throw new InvalidDataException("Invalid packed references header.");
                }

                SkipBytes(br, indexSize);
                DictSerializer serializer = new DictSerializer(br);
                serializer.Read();
                return serializer.GetData();
            }
        }

        public static byte[] CryptSourceReferences(IDictionary<string, object> repositories)
        {
            MemoryStream rawMs = new MemoryStream();
            BinaryWriter rawBw = new BinaryWriter(rawMs);
            new DictSerializer(repositories, rawBw).Write();
            rawMs.Flush();
            byte[] rawData = rawMs.ToArray();
            byte[] indexBytes = BuildPackedReferencesIndex(rawData);

            MemoryStream outMs = new MemoryStream();
            BinaryWriter outBw = new BinaryWriter(outMs, Encoding.UTF8, true);
            outBw.Write(ReferencesPackedMagic);
            outBw.Write(indexBytes.Length);
            outBw.Write((long)rawData.Length);
            outBw.Write(indexBytes);
            outBw.Write(rawData);
            outBw.Flush();

            byte[] compressed = CompressGZip(outMs.ToArray());
            return XorBytes(1379, compressed);
        }

        public static byte[] XorBytes(int key, byte[] bytes)
        {
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = (byte)(bytes[i] ^ key);
            }
            return bytes;
        }

        private static byte[] CompressGZip(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipStream gz = new GZipStream(ms, CompressionMode.Compress))
                {
                    gz.Write(data, 0, data.Length);
                }
                return ms.ToArray();
            }
        }

        private static byte[] BuildPackedReferencesIndex(byte[] rawData)
        {
            using (MemoryStream rawMs = new MemoryStream(rawData, false))
            using (BinaryReader br = new BinaryReader(rawMs, Encoding.UTF8, true))
            {
                IndexCollections collections = ReadIndexCollections(br);
                using (MemoryStream indexMs = new MemoryStream())
                using (BinaryWriter indexBw = new BinaryWriter(indexMs, Encoding.UTF8, true))
                using (MemoryStream childMs = new MemoryStream())
                using (BinaryWriter childBw = new BinaryWriter(childMs, Encoding.UTF8, true))
                {
                    indexBw.Write((long)rawData.Length);
                    byte rootCode = br.ReadByte();
                    if (rootCode != 0)
                    {
                        throw new InvalidDataException(string.Format("Unexpected root code: {0}", rootCode));
                    }

                    int count = br.ReadInt32();
                    indexBw.Write(count);
                    int childCount = 0;
                    for (int i = 0; i < count; i++)
                    {
                        string key = ReadStringProxy(br, collections);
                        long start = br.BaseStream.Position;
                        byte typeId = br.ReadByte();
                        if (typeId == 0)
                        {
                            bool lazy = LazyIndexedTopLevelKeys.Contains(key);
                            SkipDict(br, collections, lazy ? childBw : null, lazy ? key : null, ref childCount);
                        }
                        else
                        {
                            SkipValueAfterType(typeId, br, collections);
                        }

                        long end = br.BaseStream.Position;
                        indexBw.Write(key);
                        indexBw.Write(start);
                        indexBw.Write(end);
                    }

                    indexBw.Write(childCount);
                    indexBw.Flush();
                    childBw.Flush();
                    childMs.Position = 0L;
                    childMs.CopyTo(indexMs);
                    return indexMs.ToArray();
                }
            }
        }

        private static IndexCollections ReadIndexCollections(BinaryReader br)
        {
            SkipCollection(br, 4);
            SkipCollection(br, 8);
            SkipCollection(br, 4);
            SkipCollection(br, 8);
            SkipCollection(br, 1);
            return new IndexCollections
            {
                Strings = ReadStringCollection(br)
            };
        }

        private static void SkipCollection(BinaryReader br, int itemSize)
        {
            long bytesToSkip = (long)br.ReadInt32() * itemSize;
            if (bytesToSkip > 0L)
            {
                SkipBytes(br, bytesToSkip);
            }
        }

        private static string[] ReadStringCollection(BinaryReader br)
        {
            int count = br.ReadInt32();
            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                int byteCount = br.ReadInt32();
                result[i] = ReadUtf8String(br, byteCount);
            }
            return result;
        }

        private static string ReadUtf8String(BinaryReader br, int byteCount)
        {
            if (byteCount <= 0)
            {
                return string.Empty;
            }

            ArrayPool<byte> pool = ArrayPool<byte>.Shared;
            byte[] buffer = pool.Rent(byteCount);
            try
            {
                int totalRead = 0;
                while (totalRead < byteCount)
                {
                    int read = br.Read(buffer, totalRead, byteCount - totalRead);
                    if (read <= 0)
                    {
                        throw new EndOfStreamException("Unexpected end of stream while reading string.");
                    }
                    totalRead += read;
                }

                return Encoding.UTF8.GetString(buffer, 0, byteCount);
            }
            finally
            {
                pool.Return(buffer);
            }
        }

        private static string ReadStringProxy(BinaryReader br, IndexCollections collections)
        {
            byte kind = br.ReadByte();
            if (kind != 2)
            {
                throw new InvalidDataException(string.Format("Key must be proxy, got {0}", kind));
            }

            byte proxyType = br.ReadByte();
            if (proxyType != 5)
            {
                throw new InvalidDataException(string.Format("Key must be string proxy, got {0}", proxyType));
            }

            int index = br.ReadInt32();
            return collections.Strings[index] ?? string.Empty;
        }

        private static void SkipValueAfterType(byte typeId, BinaryReader br, IndexCollections collections)
        {
            if (typeId == 0)
            {
                int dummy = 0;
                SkipDict(br, collections, null, null, ref dummy);
            }
            else if (typeId == 1)
            {
                SkipArray(br, collections);
            }
            else if (typeId == 2)
            {
                SkipProxy(br);
            }
            else
            {
                throw new InvalidDataException(string.Format("Unknown typeId {0}", typeId));
            }
        }

        private static void SkipDict(BinaryReader br, IndexCollections collections, BinaryWriter childIndexWriter, string parentKey, ref int childCount)
        {
            int count = br.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                string childKey;
                if (childIndexWriter == null)
                {
                    SkipStringProxy(br);
                    childKey = null;
                }
                else
                {
                    childKey = ReadStringProxy(br, collections);
                }

                long start = br.BaseStream.Position;
                byte typeId = br.ReadByte();
                SkipValueAfterType(typeId, br, collections);
                long end = br.BaseStream.Position;
                if (childIndexWriter != null)
                {
                    childIndexWriter.Write(parentKey);
                    childIndexWriter.Write(childKey);
                    childIndexWriter.Write(start);
                    childIndexWriter.Write(end);
                    childCount++;
                }
            }
        }

        private static void SkipArray(BinaryReader br, IndexCollections collections)
        {
            int count = br.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                byte typeId = br.ReadByte();
                SkipValueAfterType(typeId, br, collections);
            }
        }

        private static void SkipProxy(BinaryReader br)
        {
            SkipBytes(br, 5L);
        }

        private static void SkipStringProxy(BinaryReader br)
        {
            SkipBytes(br, 6L);
        }

        private static void SkipBytes(BinaryReader br, long bytesToSkip)
        {
            if (bytesToSkip <= 0L)
            {
                return;
            }

            if (br.BaseStream.CanSeek)
            {
                br.BaseStream.Seek(bytesToSkip, SeekOrigin.Current);
                return;
            }

            byte[] buffer = ArrayPool<byte>.Shared.Rent((int)Math.Min(bytesToSkip, 4096L));
            try
            {
                while (bytesToSkip > 0L)
                {
                    int read = br.Read(buffer, 0, (int)Math.Min(bytesToSkip, buffer.Length));
                    if (read <= 0)
                    {
                        throw new EndOfStreamException("Unexpected end of stream while skipping bytes.");
                    }
                    bytesToSkip -= read;
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public static string GetMd5Hash(MD5 md5Hash, string input)
        {
            byte[] hash = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }
            return sb.ToString();
        }

        public static bool Checksum(byte[] response, string hash)
        {
            string md5 = GetMd5Hash(response);
            return hash.Equals(md5, StringComparison.InvariantCultureIgnoreCase);
        }

        public static string GetSourceData(string data, CompressAlgorithm algorithm)
        {
            string xored = XorData(1379, data);
            byte[] bytes = Convert.FromBase64String(xored);
            byte[] decompressed = Decompress(bytes, algorithm);
            return Encoding.UTF8.GetString(decompressed);
        }

        public static string GetSourceReferencesOld(byte[] bytes)
        {
            XorBytes(1379, bytes);
            byte[] decompressed = Decompress(bytes, CompressAlgorithm.LZ4);
            return Encoding.UTF8.GetString(decompressed);
        }

        public static string CryptSourceData(string data, CompressAlgorithm algorithm)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            byte[] compressed = Compress(bytes, algorithm);
            string base64 = Convert.ToBase64String(compressed);
            return XorData(1379, base64);
        }

        public static byte[] CryptSourceReferencesOld(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            byte[] compressed = Compress(bytes, CompressAlgorithm.LZ4);
            return XorBytes(1379, compressed);
        }

        public static string XorData(int key, string input)
        {
            char[] chars = input.ToCharArray();
            XorData(key, chars, chars.Length);
            return new string(chars);
        }

        public static void XorData(int key, char[] input, int length)
        {
            int count = Math.Min(input.Length, length);
            for (int i = 0; i < count; i++)
            {
                input[i] = (char)(input[i] ^ key);
            }
        }

        public static byte[] Compress(byte[] data, CompressAlgorithm algorithm)
        {
            if (algorithm == CompressAlgorithm.LZ4)
            {
                return CompressLZ4(data);
            }
            if (algorithm == CompressAlgorithm.GZip)
            {
                return CompressGZip(data);
            }
            return data;
        }

        private static byte[] CompressLZ4(byte[] data)
        {
            return LZ4.CompressBuffer(data, 9, true);
        }

        public static byte[] Decompress(byte[] data, CompressAlgorithm algorithm)
        {
            if (algorithm == CompressAlgorithm.LZ4)
            {
                return DecompressLZ4(data);
            }
            if (algorithm == CompressAlgorithm.GZip)
            {
                return DecompressGZip(data);
            }
            return data;
        }

        public static IEither<ValueTuple<string, GzipDecompressError>, byte[]> TryDecompressGzip(byte[] data)
        {
            if (data == null || data.Length < 3 || data[0] != 0x1f || data[1] != 0x8b)
            {
                return new Left<ValueTuple<string, GzipDecompressError>, byte[]>(
                    new ValueTuple<string, GzipDecompressError>(
                        string.Format("Provided data appears to not be in .gz format as it lacks header magic numbers. Data length: {0}", data != null ? (int?)data.Length : null),
                        GzipDecompressError.NotAGzip));
            }

            try
            {
                return new Right<ValueTuple<string, GzipDecompressError>, byte[]>(Decompress(data, CompressAlgorithm.GZip));
            }
            catch (Exception ex)
            {
                return new Left<ValueTuple<string, GzipDecompressError>, byte[]>(
                    new ValueTuple<string, GzipDecompressError>(
                        string.Format("Provided data appears to be of .gz format, but decompression failed with exception: {0}", ex),
                        GzipDecompressError.DecompressException));
            }
        }

        public static IEither<string, string> TryParseAsUtf8String(byte[] data)
        {
            try
            {
                UTF8Encoding encoding = new UTF8Encoding(false, true);
                return new Right<string, string>(encoding.GetString(data));
            }
            catch (Exception ex)
            {
                return new Left<string, string>(ex.ToString());
            }
        }

        public static IEither<string, IDictionary<string, object>> TryParseAsStringObjectDictionary(string data)
        {
            try
            {
                object parsed = JSON.Parse(data, false);
                if (parsed is IDictionary<string, object> dict)
                {
                    return new Right<string, IDictionary<string, object>>(dict);
                }

                return new Left<string, IDictionary<string, object>>(
                    string.Format("Could not parse data as IDictionary<string, object>, as it was {0} instead", parsed != null ? parsed.GetType() : null));
            }
            catch (Exception ex)
            {
                return new Left<string, IDictionary<string, object>>(ex.ToString());
            }
        }

        public static IEither<string, string> TryHexDump(byte[] data)
        {
            try
            {
                return new Right<string, string>(BitConverter.ToString(data).Replace("-", " "));
            }
            catch (Exception ex)
            {
                return new Left<string, string>(ex.ToString());
            }
        }

        public static byte[] GetArrayPreview(byte[] arr, int length)
        {
            int count = Math.Min(arr.Length, length);
            byte[] result = new byte[count];
            Array.Copy(arr, result, count);
            return result;
        }

        private static byte[] DecompressLZ4(byte[] data)
        {
            return LZ4.decompressBuffer(data);
        }

        private static byte[] DecompressGZip(byte[] data)
        {
            using (MemoryStream input = new MemoryStream(data))
            using (GZipStream gz = new GZipStream(input, CompressionMode.Decompress))
            using (MemoryStream output = new MemoryStream())
            {
                gz.CopyTo(output);
                return output.ToArray();
            }
        }

        public static string Base64Encode(string plainText)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));
        }

        public static string Base64Decode(string base64EncodedData)
        {
            byte[] bytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(bytes);
        }

        public static bool CheckCompressedSize(byte[] inBuffer, int size)
        {
            return BitConverter.ToInt32(inBuffer, inBuffer.Length - 4) <= size;
        }
    }
}

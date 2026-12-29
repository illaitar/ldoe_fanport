using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Assets.Core.Any;
using Core;
using Extensions;

namespace Assets.Core.Manager
{
    public class SaveJob : ThreadedJob
    {
        private const int CompressionLevel = 3;
        private readonly Dictionary<string, ISaveManager> _saveManagers;
        private readonly string _savePath;
        private int _base64BufferLength;

        private static readonly object sUtf8Lock = new object();
        private static readonly object sCompressLock = new object();
        private static readonly object sBase64Lock = new object();
        private static readonly object sWriteLock = new object();
        private static byte[] sUtf8Buffer = new byte[1024];
        private static byte[] sCompressedBuffer = new byte[1024];
        private static char[] sBase64Chars = new char[1024];
        private static byte[] sWriteBytes = new byte[1024];
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false, false);
        private static readonly Encoder sUtf8Encoder = Utf8NoBom.GetEncoder();
        private static readonly ConcurrentBag<CustomStringBuilder> _builderPool = new ConcurrentBag<CustomStringBuilder>();

        public SaveJob(Dictionary<string, ISaveManager> saveManagers, string savePath)
        {
            _saveManagers = saveManagers;
            _savePath = savePath;
            LoadSpecialInfo.CheckIsLoading();
        }

        public int GetBase64Length()
        {
            return _base64BufferLength;
        }

        public char[] GetBase64()
        {
            return sBase64Chars;
        }

        public byte[] GetBase64Bytes()
        {
            return sWriteBytes;
        }

        internal void RunSync()
        {
            _error = null;
            IsDone = false;
            ThreadFunction();
            IsDone = true;
        }

        private static CustomStringBuilder RentBuilder()
        {
            if (_builderPool.TryTake(out CustomStringBuilder sb))
            {
                sb.Clear();
                return sb;
            }
            return new CustomStringBuilder(1000000);
        }

        private static void ReturnBuilder(CustomStringBuilder sb)
        {
            _builderPool.Add(sb);
        }

        protected override void ThreadFunction()
        {
            int ts = CryptoManager.LastChangeTs;
            CustomStringBuilder sb = null;
            try
            {
                sb = RentBuilder();
                ISerializeWriter writer = new JsonWriter(sb);
                writer.WriteDictionaryStart();
                bool first = false;
                foreach (KeyValuePair<string, ISaveManager> kvp in _saveManagers)
                {
                    if (first)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(kvp.Key, kvp.Value);
                    first = true;
                }
                writer.WriteDictionaryEnd();

                if (CheckSave(ts, sb))
                {
                    char[] chars = sb.GetData();
                    int charLen = sb.GetLength();
                    int utf8Len;
                    lock (sUtf8Lock)
                    {
                        EnsureCapacity(ref sUtf8Buffer, charLen);
                        sUtf8Encoder.Reset();
                        sUtf8Encoder.Convert(chars, 0, charLen, sUtf8Buffer, 0, sUtf8Buffer.Length, true, out int charsUsed, out utf8Len, out bool completed);
                        if (!completed)
                        {
                            int exactBytes = Utf8NoBom.GetByteCount(chars, 0, charLen);
                            EnsureCapacity(ref sUtf8Buffer, exactBytes);
                            sUtf8Encoder.Reset();
                            utf8Len = sUtf8Encoder.GetBytes(chars, 0, charLen, sUtf8Buffer, 0, true);
                        }
                    }

                    int compressedLen;
                    lock (sCompressLock)
                    {
                        EnsureCapacity(ref sCompressedBuffer, utf8Len + utf8Len / 255 + 20);
                        compressedLen = LZ4.CompressBuffer(sUtf8Buffer, utf8Len, ref sCompressedBuffer, CompressionLevel, true);
                        if (compressedLen < 1)
                        {
                            throw new Exception("LZ4 compression failed");
                        }
                    }

                    int base64Len;
                    lock (sBase64Lock)
                    {
                        EnsureCapacity(ref sBase64Chars, (compressedLen + 2) / 3 * 4);
                        base64Len = Convert.ToBase64CharArray(sCompressedBuffer, 0, compressedLen, sBase64Chars, 0);
                        _base64BufferLength = base64Len;
                    }

                    WriteBase64ToFile(sBase64Chars, base64Len, _savePath);
                }
            }
            catch (Exception ex)
            {
                _error = ex.ToString();
                UnityEngine.Debug.LogException(ex);
            }
            finally
            {
                if (sb != null)
                {
                    ReturnBuilder(sb);
                }
            }
        }

        private static void WriteBase64ToFile(char[] base64Chars, int length, string path)
        {
            lock (sWriteLock)
            {
                EnsureCapacity(ref sWriteBytes, length);
                for (int i = 0; i < length; i++)
                {
                    sWriteBytes[i] = (byte)base64Chars[i];
                }
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 1, FileOptions.WriteThrough))
                {
                    fs.Write(sWriteBytes, 0, length);
                    fs.Flush();
                }
            }
        }

        private static void EnsureCapacity(ref byte[] buffer, int needed)
        {
            if (needed <= buffer.Length)
            {
                return;
            }
            int size = buffer.Length;
            while (size < needed)
            {
                size = size >= 1024 ? size * 2 : 1024;
            }
            buffer = new byte[size];
        }

        private static void EnsureCapacity(ref char[] buffer, int needed)
        {
            if (needed <= buffer.Length)
            {
                return;
            }
            int size = buffer.Length;
            while (size < needed)
            {
                size = size >= 1024 ? size * 2 : 1024;
            }
            buffer = new char[size];
        }

        private bool CheckSave(int ts, CustomStringBuilder sb)
        {
            if (CryptoManager.LastChangeTs != ts)
            {
                _error = SaveErrors.ChangeDataWhileSaving;
                return false;
            }
            if (LoadSpecialInfo.IsLoaded)
            {
                _error = SaveErrors.LoadedInfo;
                return false;
            }
            if (CryptoManager.Locked)
            {
                _error = SaveErrors.LockedForSave;
                return false;
            }
            return true;
        }
    }
}

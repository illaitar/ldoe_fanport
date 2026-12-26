// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Helpers.ChunkLoadingHelper

using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Text;
using fastJSON;

namespace Client.Models.References.ReferencesLoaders.Helpers
{
    public static class ChunkLoadingHelper
    {
        private sealed class CachedIndexEntry
        {
            public long Length;
            public long LastWriteUtcTicks;
            public Dictionary<string, (long start, long end)> Index;

            // PORTED_RVA: 0x4c5c7e8
            public CachedIndexEntry()
            {
            }
        }

        private enum State
        {
            SeekingStartOrKey = 0,
            SeekingKey = 1,
            ReadingKeyString = 2,
            AfterKeyExpectColon = 3,
            ExpectValueStart = 4,
            ReadingValue = 5,
        }

        private enum ValueKind
        {
            None = 0,
            Object = 1,
            Array = 2,
            String = 3,
            Primitive = 4,
        }

        private static readonly Dictionary<string, CachedIndexEntry> _cache;
        private static readonly object _cacheLock;

        // PORTED_RVA: 0x4c5ccd0
        static ChunkLoadingHelper()
        {
            _cache = new Dictionary<string, CachedIndexEntry>(StringComparer.OrdinalIgnoreCase);
            _cacheLock = new object();
        }

        // PORTED_RVA: 0x4c5a910
        public static void BuildIndexAsync(string jsonPath, string indexPath, int chunkSize = 1048576)
        {
            byte[] buffer = ArrayPool<byte>.Shared.Rent(chunkSize);
            byte[] keyBuffer = ArrayPool<byte>.Shared.Rent(256);
            try
            {
                using (FileStream input = new FileStream(jsonPath, FileMode.Open, FileAccess.Read, FileShare.Read, chunkSize, false))
                using (FileStream output = new FileStream(indexPath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (BinaryWriter bw = new BinaryWriter(output, Encoding.UTF8, false))
                {
                    bw.Write(1);
                    bw.Write(input.Length);

                    long fileOffset = 0;
                    int braceDepth = 0;
                    int bracketDepth = 0;
                    bool startedRoot = false;
                    bool inString = false;
                    bool escaped = false;
                    State state = State.SeekingStartOrKey;
                    int keyLen = 0;
                    bool keyHasEscape = false;
                    string currentKey = null;
                    ValueKind valueKind = ValueKind.None;
                    long valueStart = -1;
                    int valueBraceDepth = 0;
                    int valueBracketDepth = 0;

                    int bytesRead;
                    while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        for (int i = 0; i < bytesRead; i++)
                        {
                            byte b = buffer[i];
                            if (inString)
                            {
                                if (state == State.ReadingKeyString && (b != '"' || escaped))
                                {
                                    if (keyLen == keyBuffer.Length)
                                    {
                                        byte[] newKeyBuffer = ArrayPool<byte>.Shared.Rent(keyBuffer.Length * 2);
                                        Buffer.BlockCopy(keyBuffer, 0, newKeyBuffer, 0, keyLen);
                                        ArrayPool<byte>.Shared.Return(keyBuffer, false);
                                        keyBuffer = newKeyBuffer;
                                    }
                                    keyBuffer[keyLen++] = b;
                                    if (b == '\\')
                                    {
                                        keyHasEscape = true;
                                    }
                                }

                                if (escaped)
                                {
                                    escaped = false;
                                }
                                else if (b == '\\')
                                {
                                    escaped = true;
                                }
                                else if (b == '"')
                                {
                                    inString = false;
                                    if (state == State.ReadingKeyString)
                                    {
                                        string key = Encoding.UTF8.GetString(keyBuffer, 0, keyLen);
                                        if (keyHasEscape)
                                        {
                                            key = JsonUnescape(key);
                                        }
                                        currentKey = key;
                                        state = State.AfterKeyExpectColon;
                                    }
                                    else if (state == State.ReadingValue && valueKind == ValueKind.String)
                                    {
                                        WriteEntry(bw, currentKey, valueStart, fileOffset + i + 1);
                                        currentKey = null;
                                        valueStart = -1;
                                        valueKind = ValueKind.None;
                                        valueBraceDepth = 0;
                                        valueBracketDepth = 0;
                                        state = State.SeekingKey;
                                    }
                                }
                                continue;
                            }

                            if (!startedRoot)
                            {
                                if (IsWs(b))
                                {
                                    continue;
                                }
                                if (b != '{')
                                {
                                    throw new FormatException("JSON must begin with '{'. File with error: " + jsonPath);
                                }
                                startedRoot = true;
                                braceDepth = 1;
                                bracketDepth = 0;
                                state = State.SeekingKey;
                                continue;
                            }

                            long pos = fileOffset + i;

                            if (state == State.ExpectValueStart)
                            {
                                if (!IsWs(b))
                                {
                                    valueStart = pos;
                                    if (b == '{')
                                    {
                                        valueKind = ValueKind.Object;
                                        valueBraceDepth = 0;
                                        state = State.ReadingValue;
                                    }
                                    else if (b == '[')
                                    {
                                        valueKind = ValueKind.Array;
                                        valueBracketDepth = 0;
                                        state = State.ReadingValue;
                                    }
                                    else if (b == '"')
                                    {
                                        valueKind = ValueKind.String;
                                        state = State.ReadingValue;
                                    }
                                    else
                                    {
                                        valueKind = ValueKind.Primitive;
                                        state = State.ReadingValue;
                                    }
                                }
                            }

                            if (state == State.ReadingValue && valueKind == ValueKind.Primitive)
                            {
                                if (b == ',' || (b == '}' && braceDepth == 1 && bracketDepth == 0))
                                {
                                    WriteEntry(bw, currentKey, valueStart, pos);
                                    currentKey = null;
                                    valueStart = -1;
                                    valueKind = ValueKind.None;
                                    valueBraceDepth = 0;
                                    valueBracketDepth = 0;
                                    state = State.SeekingKey;
                                }
                            }

                            if (b == '"')
                            {
                                inString = true;
                                if (state == State.SeekingKey && braceDepth == 1 && bracketDepth == 0)
                                {
                                    keyLen = 0;
                                    keyHasEscape = false;
                                    state = State.ReadingKeyString;
                                }
                            }
                            else if (b == '{')
                            {
                                braceDepth++;
                                if (state == State.ReadingValue && valueKind == ValueKind.Object)
                                {
                                    valueBraceDepth++;
                                }
                            }
                            else if (b == '}')
                            {
                                if (state == State.ReadingValue && valueKind == ValueKind.Object)
                                {
                                    valueBraceDepth--;
                                    if (valueBraceDepth == 0)
                                    {
                                        WriteEntry(bw, currentKey, valueStart, pos + 1);
                                        currentKey = null;
                                        valueStart = -1;
                                        valueKind = ValueKind.None;
                                        valueBraceDepth = 0;
                                        valueBracketDepth = 0;
                                        state = State.SeekingKey;
                                    }
                                }
                                braceDepth--;
                                if (braceDepth == 0)
                                {
                                    return;
                                }
                            }
                            else if (b == '[')
                            {
                                bracketDepth++;
                                if (state == State.ReadingValue && valueKind == ValueKind.Array)
                                {
                                    valueBracketDepth++;
                                }
                            }
                            else if (b == ']')
                            {
                                if (state == State.ReadingValue && valueKind == ValueKind.Array)
                                {
                                    valueBracketDepth--;
                                    if (valueBracketDepth == 0)
                                    {
                                        WriteEntry(bw, currentKey, valueStart, pos + 1);
                                        currentKey = null;
                                        valueStart = -1;
                                        valueKind = ValueKind.None;
                                        valueBraceDepth = 0;
                                        valueBracketDepth = 0;
                                        state = State.SeekingKey;
                                    }
                                }
                                bracketDepth--;
                            }
                            else if (b == ':')
                            {
                                if (state == State.AfterKeyExpectColon)
                                {
                                    state = State.ExpectValueStart;
                                }
                            }
                        }

                        fileOffset += bytesRead;
                    }
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer, false);
                ArrayPool<byte>.Shared.Return(keyBuffer, false);
            }
        }

        // PORTED_RVA: 0x4c5bbc0
        public static Dictionary<string, (long start, long end)> LoadIndex(string indexPath, long expectedJsonLength)
        {
            using (FileStream fs = new FileStream(indexPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (BinaryReader br = new BinaryReader(fs, Encoding.UTF8, false))
            {
                if (br.ReadInt32() != 1)
                {
                    throw new NotSupportedException("Unsupported index version.");
                }
                if (br.ReadInt64() != expectedJsonLength)
                {
                    throw new InvalidOperationException("Different JSON lengths.");
                }
                Dictionary<string, (long start, long end)> result = new Dictionary<string, (long start, long end)>(1024);
                while (fs.Position < fs.Length)
                {
                    string key = br.ReadString();
                    long start = br.ReadInt64();
                    long end = br.ReadInt64();
                    result[key] = (start, end);
                }
                return result;
            }
        }

        // PORTED_RVA: 0x4c5c090
        public static void CreateLoader(Dictionary<string, object> node, string dataPath, string path)
        {
            string jsonPath = Path.Combine(dataPath, path);
            FileInfo fileInfo = new FileInfo(jsonPath);
            long length = fileInfo.Length;
            long lastWriteUtcTicks = fileInfo.LastWriteTimeUtc.Ticks;

            Dictionary<string, (long start, long end)> index = null;
            lock (_cacheLock)
            {
                if (_cache.TryGetValue(jsonPath, out CachedIndexEntry entry) &&
                    entry.Length == length &&
                    entry.LastWriteUtcTicks == lastWriteUtcTicks)
                {
                    index = entry.Index;
                }
            }

            if (index == null)
            {
                string tempIndexPath = Path.Combine(Path.GetTempPath(), string.Format("{0}_{1:N}_idx", Path.GetFileName(path), Guid.NewGuid()));
                try
                {
                    BuildIndexAsync(jsonPath, tempIndexPath, 1048576);
                    index = LoadIndex(tempIndexPath, length);
                }
                finally
                {
                    if (File.Exists(tempIndexPath))
                    {
                        File.Delete(tempIndexPath);
                    }
                }

                lock (_cacheLock)
                {
                    _cache[jsonPath] = new CachedIndexEntry
                    {
                        Length = length,
                        LastWriteUtcTicks = lastWriteUtcTicks,
                        Index = index
                    };
                }
            }

            foreach (KeyValuePair<string, (long start, long end)> kv in index)
            {
                (long start, long end) range = kv.Value;
                node[kv.Key] = (Func<IDictionary<string, object>>)(() =>
                {
                    string slice = ReadValueSliceAsStringAsync(jsonPath, range.start, range.end, 1048576);
                    return (IDictionary<string, object>)JSON.Parse(slice, true);
                });
            }
        }

        // PORTED_RVA: 0x4c5c7f8
        public static string ReadValueSliceAsStringAsync(string jsonPath, long start, long endExclusive, int bufferSize = 1048576)
        {
            long length = endExclusive - start;
            if (length < 0 || length > int.MaxValue)
            {
                throw new ArgumentOutOfRangeException("endExclusive", "Fragment is too big or wrong offsets.");
            }
            byte[] buffer = ArrayPool<byte>.Shared.Rent((int)length);
            try
            {
                using (FileStream fs = new FileStream(jsonPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize, false))
                {
                    fs.Seek(start, SeekOrigin.Begin);
                    int total = 0;
                    int count = (int)length;
                    while (total < count)
                    {
                        int read = fs.Read(buffer, total, count - total);
                        if (read == 0)
                        {
                            break;
                        }
                        total += read;
                    }
                    if (total != count)
                    {
                        throw new EndOfStreamException("Error reading fragment by index.");
                    }
                    return Encoding.UTF8.GetString(buffer, 0, count);
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer, false);
            }
        }

        // PORTED_RVA: 0x4c5b724
        private static bool IsWs(byte b)
        {
            return b == ' ' || b == '\t' || b == '\r' || b == '\n';
        }

        // PORTED_RVA: 0x4c5b744
        private static void WriteEntry(BinaryWriter bw, string key, long start, long end)
        {
            if (key == null)
            {
                throw new FormatException("Key is null.");
            }
            if (start < 0 || end <= start)
            {
                throw new FormatException(string.Format("Wrong range for key='{0}': {1}..{2}", key, start, end));
            }
            bw.Write(key);
            bw.Write(start);
            bw.Write(end);
        }

        // PORTED_RVA: 0x4c5b8a4
        private static string JsonUnescape(string raw)
        {
            if (raw.IndexOf('\\') < 0)
            {
                return raw;
            }
            StringBuilder sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c != '\\')
                {
                    sb.Append(c);
                    continue;
                }
                if (++i >= raw.Length)
                {
                    throw new FormatException("Bad JSON escape at end of string.");
                }
                char esc = raw[i];
                switch (esc)
                {
                    case '"':
                        sb.Append('"');
                        break;
                    case '\\':
                        sb.Append('\\');
                        break;
                    case '/':
                        sb.Append('/');
                        break;
                    case 'b':
                        sb.Append('\b');
                        break;
                    case 'f':
                        sb.Append('\f');
                        break;
                    case 'n':
                        sb.Append('\n');
                        break;
                    case 'r':
                        sb.Append('\r');
                        break;
                    case 't':
                        sb.Append('\t');
                        break;
                    case 'u':
                        if (i + 4 >= raw.Length)
                        {
                            throw new FormatException("Bad \\uXXXX escape.");
                        }
                        int code = Hex4(raw, i + 1);
                        i += 4;
                        sb.Append((char)code);
                        break;
                    default:
                        throw new FormatException(string.Format("Unsupported JSON escape: \\{0}", esc));
                }
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x4c5cbec
        private static int Hex4(string s, int start)
        {
            int val = 0;
            for (int i = 0; i < 4; i++)
            {
                char c = s[start + i];
                int d;
                if (c >= '0' && c <= '9')
                {
                    d = c - '0';
                }
                else if (c >= 'a' && c <= 'f')
                {
                    d = c - 'a' + 10;
                }
                else if (c >= 'A' && c <= 'F')
                {
                    d = c - 'A' + 10;
                }
                else
                {
                    throw new FormatException("Bad hex in \\uXXXX.");
                }
                val = (val << 4) | d;
            }
            return val;
        }
    }
}

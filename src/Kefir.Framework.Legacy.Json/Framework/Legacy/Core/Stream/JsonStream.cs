// PORTED_CLASS: Framework.Legacy.Core.Stream.JsonStream
using System.Globalization;
using System.Text;

namespace Framework.Legacy.Core.Stream
{
    public class JsonStream : Stream
    {
        private readonly StringBuilder _stringBuilder = new StringBuilder();
        private int _level;

        // PORTED_RVA: 0x88ff560
        public JsonStream()
        {
        }

        // PORTED_RVA: 0x88feb68
        public override void Write(bool value)
        {
            _stringBuilder.Append(value ? "true" : "false");
            Next();
        }

        // PORTED_RVA: 0x88fec38
        public override void Write(byte value)
        {
            _stringBuilder.Append(value.ToString(NumberFormatInfo.InvariantInfo));
            Next();
        }

        // PORTED_RVA: 0x88fec90
        public override void Write(short value)
        {
            _stringBuilder.Append(value.ToString(NumberFormatInfo.InvariantInfo));
            Next();
        }

        // PORTED_RVA: 0x88fece8
        public override void Write(int value)
        {
            _stringBuilder.Append(value.ToString(NumberFormatInfo.InvariantInfo));
            Next();
        }

        // PORTED_RVA: 0x88fed40
        public override void Write(long value)
        {
            _stringBuilder.Append(value.ToString(NumberFormatInfo.InvariantInfo));
            Next();
        }

        // PORTED_RVA: 0x88fed98
        public override void Write(float value)
        {
            _stringBuilder.Append(value.ToString(NumberFormatInfo.InvariantInfo));
            Next();
        }

        // PORTED_RVA: 0x88fedf0
        public override void Write(double value)
        {
            _stringBuilder.Append(value.ToString(NumberFormatInfo.InvariantInfo));
            Next();
        }

        // PORTED_RVA: 0x88fee48
        public override void Write(string value)
        {
            if (value == null)
            {
                WriteNull();
                return;
            }
            WriteString(value);
            Next();
        }

        // PORTED_RVA: 0x88ff07c
        public override void Write(byte[] value)
        {
            if (value == null)
            {
                WriteNull();
                return;
            }
            WriteString(Encoding.UTF8.GetString(value));
            Next();
        }

        // PORTED_RVA: 0x88ff0ec
        public override void WriteKey(string key)
        {
            _stringBuilder.Append("\"");
            _stringBuilder.Append(key);
            _stringBuilder.Append("\":");
        }

        // PORTED_RVA: 0x88ff180
        public override void BeginDictionary(uint capacity)
        {
            _level++;
            _stringBuilder.Append("{");
            if (capacity == 0)
            {
                Next();
            }
        }

        // PORTED_RVA: 0x88ff21c
        public override void EndDictionary()
        {
            _level--;
            _stringBuilder.Length--;
            _stringBuilder.Append("}");
            Next();
        }

        // PORTED_RVA: 0x88ff2a8
        public override void BeginList(uint capacity)
        {
            _level++;
            _stringBuilder.Append("[");
            if (capacity == 0)
            {
                Next();
            }
        }

        // PORTED_RVA: 0x88ff344
        public override void EndList()
        {
            _level--;
            _stringBuilder.Length--;
            _stringBuilder.Append("]");
            Next();
        }

        // PORTED_RVA: 0x88ff3d0
        public override void BeginTuple(uint capacity)
        {
            BeginList(capacity);
        }

        // PORTED_RVA: 0x88ff3e0
        public override void EndTuple()
        {
            EndList();
        }

        // PORTED_RVA: 0x88ff3f0
        public override void WriteAtom(string atom)
        {
            _stringBuilder.Append("\"");
            _stringBuilder.Append(atom);
            _stringBuilder.Append("\"");
            Next();
        }

        // PORTED_RVA: 0x88ff478
        public override void WriteNull()
        {
            _stringBuilder.Append("null");
            Next();
        }

        // PORTED_RVA: 0x88ff4d4
        public override byte[] ToArray()
        {
            if (_level == 0)
            {
                _level = -1;
                _stringBuilder.Length--;
            }
            return Encoding.UTF8.GetBytes(_stringBuilder.ToString());
        }

        // PORTED_RVA: 0x88febe4
        private void Next()
        {
            _stringBuilder.Append(",");
        }

        // PORTED_RVA: 0x88fee80
        private void WriteString(string value)
        {
            _stringBuilder.Append('"');
            int runIndex = -1;
            int length = value.Length;
            for (int i = 0; i < length; i++)
            {
                char c = value[i];
                if (c >= ' ' && c < 128 && c != '"' && c != '\\')
                {
                    if (runIndex == -1)
                    {
                        runIndex = i;
                    }
                    continue;
                }
                if (runIndex != -1)
                {
                    _stringBuilder.Append(value, runIndex, i - runIndex);
                    runIndex = -1;
                }
                switch (c)
                {
                    case '\t':
                        _stringBuilder.Append("\\t");
                        break;
                    case '\r':
                        _stringBuilder.Append("\\r");
                        break;
                    case '\n':
                        _stringBuilder.Append("\\n");
                        break;
                    case '"':
                    case '\\':
                        _stringBuilder.Append('\\');
                        _stringBuilder.Append(c);
                        break;
                    default:
                        _stringBuilder.Append(c);
                        break;
                }
            }
            if (runIndex != -1)
            {
                _stringBuilder.Append(value, runIndex, value.Length - runIndex);
            }
            _stringBuilder.Append('"');
        }
    }
}

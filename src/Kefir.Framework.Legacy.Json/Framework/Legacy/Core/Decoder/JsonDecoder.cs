// PORTED_CLASS: Framework.Legacy.Core.Decoder.JsonDecoder
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Decoder
{
    public class JsonDecoder : Decoder
    {
        private enum Token : int
        {
            None = -1,
            CurlyOpen = 0,
            CurlyClose = 1,
            SquaredOpen = 2,
            SquaredClose = 3,
            Colon = 4,
            Comma = 5,
            String = 6,
            Number = 7,
            True = 8,
            False = 9,
            Null = 10,
        }

        private Token _lookAheadToken;
        private int _index;

        // PORTED_RVA: 0x89008d4
        public JsonDecoder()
        {
        }

        // PORTED_RVA: 0x88ff710
        public override IValue Decode(byte[] data)
        {
            string json = Encoding.UTF8.GetString(data);
            StringBuilder stringBuilder = new StringBuilder();
            _lookAheadToken = Token.None;
            _index = 0;
            return ParseValue(json, stringBuilder);
        }

        // PORTED_RVA: 0x88ff7a8
        private IValue ParseValue(string json, StringBuilder stringBuilder)
        {
            switch (LookAhead(json))
            {
                case Token.Number:
                    return ParseNumber(json);
                case Token.String:
                    return new StringValue(ParseString(json, stringBuilder));
                case Token.CurlyOpen:
                    return ParseObject(json, stringBuilder);
                case Token.SquaredOpen:
                    return ParseArray(json, stringBuilder);
                case Token.True:
                    ConsumeToken();
                    return new BoolValue(true);
                case Token.False:
                    ConsumeToken();
                    return new BoolValue(false);
                case Token.Null:
                    ConsumeToken();
                    return new NullValue();
            }
            throw new Exception("Unrecognized token at index" + _index);
        }

        // PORTED_RVA: 0x88ff9d0
        private IValue ParseObject(string json, StringBuilder stringBuilder)
        {
            IDictionary<string, IValue> table = new Dictionary<string, IValue>();
            ConsumeToken();
            while (true)
            {
                switch (LookAhead(json))
                {
                    case Token.Comma:
                        ConsumeToken();
                        break;
                    case Token.CurlyClose:
                        ConsumeToken();
                        return new DictionaryValue(table);
                    default:
                        string name = ParseString(json, stringBuilder);
                        if (NextToken(json) != Token.Colon)
                        {
                            throw new Exception("Expected colon at index " + _index);
                        }
                        IValue value = ParseValue(json, stringBuilder);
                        table[name] = value;
                        break;
                }
            }
        }

        // PORTED_RVA: 0x88ffc0c
        private void ConsumeToken()
        {
            _lookAheadToken = Token.None;
        }

        // PORTED_RVA: 0x88ffc18
        private Token LookAhead(string json)
        {
            if (_lookAheadToken != Token.None)
            {
                return _lookAheadToken;
            }
            return _lookAheadToken = NextTokenCore(json);
        }

        // PORTED_RVA: 0x88ffc40
        private string ParseString(string json, StringBuilder stringBuilder)
        {
            ConsumeToken();
            stringBuilder.Length = 0;
            int runIndex = -1;
            while (_index < json.Length)
            {
                char c = json[_index++];
                if (c == '"')
                {
                    if (runIndex != -1)
                    {
                        if (stringBuilder.Length == 0)
                        {
                            return json.Substring(runIndex, _index - runIndex - 1);
                        }
                        stringBuilder.Append(json, runIndex, _index - runIndex - 1);
                    }
                    return stringBuilder.ToString();
                }
                if (c != '\\')
                {
                    if (runIndex == -1)
                    {
                        runIndex = _index - 1;
                    }
                    continue;
                }
                if (_index == json.Length)
                {
                    break;
                }
                if (runIndex != -1)
                {
                    stringBuilder.Append(json, runIndex, _index - runIndex - 1);
                    runIndex = -1;
                }
                switch (json[_index++])
                {
                    case '"':
                        stringBuilder.Append('"');
                        break;
                    case '\\':
                        stringBuilder.Append('\\');
                        break;
                    case '/':
                        stringBuilder.Append('/');
                        break;
                    case 'b':
                        stringBuilder.Append('\b');
                        break;
                    case 'f':
                        stringBuilder.Append('\f');
                        break;
                    case 'n':
                        stringBuilder.Append('\n');
                        break;
                    case 'r':
                        stringBuilder.Append('\r');
                        break;
                    case 't':
                        stringBuilder.Append('\t');
                        break;
                    case 'u':
                        int remainingLength = json.Length - _index;
                        if (remainingLength < 4)
                        {
                            break;
                        }
                        uint codePoint = ParseUnicode(json[_index], json[_index + 1], json[_index + 2], json[_index + 3]);
                        stringBuilder.Append((char)codePoint);
                        _index += 4;
                        break;
                }
            }
            throw new Exception("Unexpectedly reached end of string");
        }

        // PORTED_RVA: 0x88fff64
        private Token NextToken(string json)
        {
            Token result = _lookAheadToken != Token.None ? _lookAheadToken : NextTokenCore(json);
            _lookAheadToken = Token.None;
            return result;
        }

        // PORTED_RVA: 0x88fff90
        private IValue ParseArray(string json, StringBuilder stringBuilder)
        {
            IList<IValue> array = new List<IValue>();
            ConsumeToken();
            while (true)
            {
                switch (LookAhead(json))
                {
                    case Token.Comma:
                        ConsumeToken();
                        break;
                    case Token.SquaredClose:
                        ConsumeToken();
                        return new ListValue(array);
                    default:
                        array.Add(ParseValue(json, stringBuilder));
                        break;
                }
            }
        }

        // PORTED_RVA: 0x8900110
        private IValue ParseNumber(string json)
        {
            ConsumeToken();
            int startIndex = _index - 1;
            bool dec = false;
            do
            {
                if (_index == json.Length)
                {
                    break;
                }
                char c = json[_index];
                if ((c >= '0' && c <= '9') || c == '.' || c == '-' || c == '+' || c == 'e' || c == 'E')
                {
                    if (c == '.' || c == 'e' || c == 'E')
                    {
                        dec = true;
                    }
                    if (++_index == json.Length)
                    {
                        break;
                    }
                    continue;
                }
                break;
            } while (true);

            if (dec)
            {
                string s = json.Substring(startIndex, _index - startIndex);
                return new DoubleValue(double.Parse(s, NumberFormatInfo.InvariantInfo));
            }
            return new LongValue(CreateLong(out long num, json, startIndex, _index - startIndex));
        }

        // PORTED_RVA: 0x89002b0
        private uint ParseUnicode(char c1, char c2, char c3, char c4)
        {
            uint p1 = ParseSingleChar(c1, 0x1000u);
            uint p2 = ParseSingleChar(c2, 0x100u);
            uint p3 = ParseSingleChar(c3, 0x10u);
            uint p4 = ParseSingleChar(c4, 1u);
            return p1 + p2 + p3 + p4;
        }

        // PORTED_RVA: 0x89003fc
        private uint ParseSingleChar(char c1, uint multipliyer)
        {
            uint p1 = 0u;
            if (c1 >= '0' && c1 <= '9')
            {
                p1 = (uint)(c1 - '0') * multipliyer;
            }
            else if (c1 >= 'A' && c1 <= 'F')
            {
                p1 = (uint)(c1 - 'A' + 10) * multipliyer;
            }
            else if (c1 >= 'a' && c1 <= 'f')
            {
                p1 = (uint)(c1 - 'a' + 10) * multipliyer;
            }
            return p1;
        }

        // PORTED_RVA: 0x8900440
        private long CreateLong(out long num, string str, int index, int count)
        {
            num = 0L;
            bool neg = false;
            for (int x = 0; x < count; x++, index++)
            {
                char cc = str[index];
                if (cc == '-')
                {
                    neg = true;
                }
                else if (cc == '+')
                {
                    neg = false;
                }
                else
                {
                    num *= 10L;
                    num += cc - '0';
                }
            }
            if (neg)
            {
                num = -num;
            }
            return num;
        }

        // PORTED_RVA: 0x890051c
        private Token NextTokenCore(string json)
        {
            char c;
            do
            {
                c = json[_index];
                if (c > ' ')
                {
                    break;
                }
                if (c != ' ' && c != '\t' && c != '\n' && c != '\r')
                {
                    break;
                }
            } while (++_index < json.Length);

            if (_index == json.Length)
            {
                throw new Exception("Reached end of string unexpectedly");
            }

            c = json[_index];
            _index++;
            switch (c)
            {
                case '{':
                    return Token.CurlyOpen;
                case '}':
                    return Token.CurlyClose;
                case '[':
                    return Token.SquaredOpen;
                case ']':
                    return Token.SquaredClose;
                case ',':
                    return Token.Comma;
                case '"':
                    return Token.String;
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                case '-':
                case '+':
                case '.':
                    return Token.Number;
                case ':':
                    return Token.Colon;
                case 'f':
                    if (json.Length - _index >= 4
                        && json[_index] == 'a'
                        && json[_index + 1] == 'l'
                        && json[_index + 2] == 's'
                        && json[_index + 3] == 'e')
                    {
                        _index += 4;
                        return Token.False;
                    }
                    break;
                case 't':
                    if (json.Length - _index >= 3
                        && json[_index] == 'r'
                        && json[_index + 1] == 'u'
                        && json[_index + 2] == 'e')
                    {
                        _index += 3;
                        return Token.True;
                    }
                    break;
                case 'n':
                    if (json.Length - _index >= 3
                        && json[_index] == 'u'
                        && json[_index + 1] == 'l'
                        && json[_index + 2] == 'l')
                    {
                        _index += 3;
                        return Token.Null;
                    }
                    break;
            }
            throw new Exception("Could not find token at index " + --_index);
        }
    }
}

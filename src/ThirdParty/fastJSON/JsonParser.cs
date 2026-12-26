// PORTED_CLASS: fastJSON.JsonParser
using System;
using System.Collections.Generic;
using System.Text;
using Extensions;

namespace fastJSON
{
    internal sealed class JsonParser
    {
        private enum Token
        {
            None = -1,
            Curly_Open = 0,
            Curly_Close = 1,
            Squared_Open = 2,
            Squared_Close = 3,
            Colon = 4,
            Comma = 5,
            String = 6,
            Number = 7,
            True = 8,
            False = 9,
            Null = 10,
        }

        private readonly string json;
        private readonly bool _cacheStrings;
        private readonly StringBuilder s = new StringBuilder(120);
        private Token lookAheadToken = Token.None;
        private int index;

        // PORTED_RVA: 0x9582b38
        internal JsonParser(string json, bool cacheStrings)
        {
            this.json = json;
            _cacheStrings = cacheStrings;
        }

        // PORTED_RVA: 0x9582bdc
        public object Decode()
        {
            return ParseValue();
        }

        // PORTED_RVA: 0x95897b8
        private Dictionary<string, object> ParseObject()
        {
            Dictionary<string, object> table = new Dictionary<string, object>();
            ConsumeToken();
            while (true)
            {
                switch (LookAhead())
                {
                    case Token.Comma:
                        ConsumeToken();
                        break;
                    case Token.Curly_Close:
                        ConsumeToken();
                        return table;
                    default:
                    {
                        string name = ParseString();
                        if (NextToken() != Token.Colon)
                        {
                            throw new Exception("Expected colon at index " + index);
                        }

                        object value = ParseValue();
                        table[name] = value;
                        break;
                    }
                }
            }
        }

        // PORTED_RVA: 0x9589d54
        private List<object> ParseArray()
        {
            List<object> array = new List<object>();
            ConsumeToken();
            while (true)
            {
                switch (LookAhead())
                {
                    case Token.Comma:
                        ConsumeToken();
                        break;
                    case Token.Squared_Close:
                        ConsumeToken();
                        return array;
                    default:
                        array.Add(ParseValue());
                        break;
                }
            }
        }

        // PORTED_RVA: 0x9589650
        private object ParseValue()
        {
            switch (LookAhead())
            {
                case Token.Number:
                    return ParseNumber();
                case Token.String:
                    return ParseString();
                case Token.Curly_Open:
                    return ParseObject();
                case Token.Squared_Open:
                    return ParseArray();
                case Token.True:
                    ConsumeToken();
                    return true;
                case Token.False:
                    ConsumeToken();
                    return false;
                case Token.Null:
                    ConsumeToken();
                    return null;
                default:
                    throw new Exception("Unrecognized token at index" + index);
            }
        }

        // PORTED_RVA: 0x9589978
        private string ParseString()
        {
            ConsumeToken();
            s.Length = 0;
            int runIndex = -1;
            int l = json.Length;
            while (index < l)
            {
                char c = json[index++];
                if (c == '"')
                {
                    if (runIndex != -1)
                    {
                        if (s.Length == 0)
                        {
                            return StringPrivate.Get(json.Substring(runIndex, index - runIndex - 1), _cacheStrings);
                        }

                        s.Append(json, runIndex, index - runIndex - 1);
                    }

                    return StringPrivate.Get(s.ToString(), _cacheStrings);
                }

                if (c != '\\')
                {
                    if (runIndex == -1)
                    {
                        runIndex = index - 1;
                    }
                    continue;
                }

                if (index == l)
                {
                    break;
                }

                if (runIndex != -1)
                {
                    s.Append(json, runIndex, index - runIndex - 1);
                    runIndex = -1;
                }

                switch (json[index++])
                {
                    case '"':
                        s.Append('"');
                        break;
                    case '\\':
                        s.Append('\\');
                        break;
                    case '/':
                        s.Append('/');
                        break;
                    case 'b':
                        s.Append('\b');
                        break;
                    case 'f':
                        s.Append('\f');
                        break;
                    case 'n':
                        s.Append('\n');
                        break;
                    case 'r':
                        s.Append('\r');
                        break;
                    case 't':
                        s.Append('\t');
                        break;
                    case 'u':
                    {
                        int remainingLength = l - index;
                        if (remainingLength < 4)
                        {
                            break;
                        }

                        uint codePoint = ParseUnicode(json[index], json[index + 1], json[index + 2], json[index + 3]);
                        s.Append((char)codePoint);
                        index += 4;
                        break;
                    }
                }
            }

            throw new Exception("Unexpectedly reached end of string");
        }

        // PORTED_RVA: 0x958a190
        private uint ParseSingleChar(char c1, uint multipliyer)
        {
            uint p1 = 0;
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

        // PORTED_RVA: 0x958a044
        private uint ParseUnicode(char c1, char c2, char c3, char c4)
        {
            uint p1 = ParseSingleChar(c1, 0x1000);
            uint p2 = ParseSingleChar(c2, 0x100);
            uint p3 = ParseSingleChar(c3, 0x10);
            uint p4 = ParseSingleChar(c4, 1);
            return p1 + p2 + p3 + p4;
        }

        // PORTED_RVA: 0x958a1d4
        private long CreateLong(string s)
        {
            long num = 0L;
            bool neg = false;
            foreach (char cc in s)
            {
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

            return neg ? -num : num;
        }

        // PORTED_RVA: 0x9589e80
        private object ParseNumber()
        {
            ConsumeToken();
            int startIndex = index - 1;
            bool dec = false;
            do
            {
                if (index == json.Length)
                {
                    break;
                }

                char c = json[index];
                if ((c >= '0' && c <= '9') || c == '.' || c == '-' || c == '+' || c == 'e' || c == 'E')
                {
                    if (c == '.' || c == 'e' || c == 'E')
                    {
                        dec = true;
                    }

                    if (++index == json.Length)
                    {
                        break;
                    }
                    continue;
                }
                break;
            } while (true);

            bool neg = false;
            char first = json[startIndex];
            if (first == '-')
            {
                neg = true;
                startIndex++;
            }
            else if (first == '+')
            {
                startIndex++;
            }

            int count = index - startIndex;
            if (dec)
            {
                return JSON.CreateDouble(json, startIndex, count, neg);
            }

            return JSON.CreateLong(json, startIndex, count, neg);
        }

        // PORTED_RVA: 0x9589950
        private Token LookAhead()
        {
            if (lookAheadToken != Token.None)
            {
                return lookAheadToken;
            }

            return lookAheadToken = NextTokenCore();
        }

        // PORTED_RVA: 0x9589944
        private void ConsumeToken()
        {
            lookAheadToken = Token.None;
        }

        // PORTED_RVA: 0x9589d28
        private Token NextToken()
        {
            Token result = lookAheadToken != Token.None ? lookAheadToken : NextTokenCore();
            lookAheadToken = Token.None;
            return result;
        }

        // PORTED_RVA: 0x958a27c
        private Token NextTokenCore()
        {
            char c;
            do
            {
                c = json[index];
                if (c == '/' && json[index + 1] == '/')
                {
                    index += 2;
                    do
                    {
                        c = json[index];
                        if (c == '\r' || c == '\n')
                        {
                            break;
                        }
                    } while (++index < json.Length);
                }

                if (c > ' ')
                {
                    break;
                }

                if (c != ' ' && c != '\t' && c != '\n' && c != '\r')
                {
                    break;
                }
            } while (++index < json.Length);

            if (index == json.Length)
            {
                throw new Exception("Reached end of string unexpectedly");
            }

            c = json[index];
            index++;
            switch (c)
            {
                case '{':
                    return Token.Curly_Open;
                case '}':
                    return Token.Curly_Close;
                case '[':
                    return Token.Squared_Open;
                case ']':
                    return Token.Squared_Close;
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
                    if (json.Length - index >= 4 &&
                        json[index] == 'a' &&
                        json[index + 1] == 'l' &&
                        json[index + 2] == 's' &&
                        json[index + 3] == 'e')
                    {
                        index += 4;
                        return Token.False;
                    }
                    break;
                case 't':
                    if (json.Length - index >= 3 &&
                        json[index] == 'r' &&
                        json[index + 1] == 'u' &&
                        json[index + 2] == 'e')
                    {
                        index += 3;
                        return Token.True;
                    }
                    break;
                case 'n':
                    if (json.Length - index >= 3 &&
                        json[index] == 'u' &&
                        json[index + 1] == 'l' &&
                        json[index + 2] == 'l')
                    {
                        index += 3;
                        return Token.Null;
                    }
                    break;
            }

            throw new Exception("Could not find token at index " + --index);
        }
    }
}

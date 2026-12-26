// PORTED_CLASS: I2.Loc.SimpleJSON.JSONNode

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace I2.Loc.SimpleJSON
{
    public class JSONNode
    {
        // PORTED_RVA: 0x8c97be8
        public virtual void Add(string aKey, JSONNode aItem)
        {
        }

        public virtual JSONNode this[int aIndex]
        {
            // PORTED_RVA: 0x8c97bec
            get { return null; }
            // PORTED_RVA: 0x8c97bf4
            set { }
        }

        public virtual JSONNode this[string aKey]
        {
            // PORTED_RVA: 0x8c97bf8
            get { return null; }
            // PORTED_RVA: 0x8c97c00
            set { }
        }

        public virtual string Value
        {
            // PORTED_RVA: 0x8c97c04
            get { return ""; }
            // PORTED_RVA: 0x8c97c44
            set { }
        }

        public virtual int Count
        {
            // PORTED_RVA: 0x8c97c48
            get { return 0; }
        }

        // PORTED_RVA: 0x8c97c50
        public virtual void Add(JSONNode aItem)
        {
            Add("", aItem);
        }

        // PORTED_RVA: 0x8c97cb0
        public virtual JSONNode Remove(string aKey)
        {
            return null;
        }

        // PORTED_RVA: 0x8c97cb8
        public virtual JSONNode Remove(int aIndex)
        {
            return null;
        }

        // PORTED_RVA: 0x8c97cc0
        public virtual JSONNode Remove(JSONNode aNode)
        {
            return aNode;
        }

        public virtual IEnumerable<JSONNode> Childs
        {
            // PORTED_RVA: 0x8c97cc8
            get { yield break; }
        }

        public IEnumerable<JSONNode> DeepChilds
        {
            // PORTED_RVA: 0x8c97d20
            get
            {
                foreach (JSONNode C in Childs)
                {
                    foreach (JSONNode D in C.DeepChilds)
                    {
                        yield return D;
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c97d94
        public override string ToString()
        {
            return "JSONNode";
        }

        // PORTED_RVA: 0x8c97dd4
        public virtual string ToString(string aPrefix)
        {
            return "JSONNode";
        }

        public virtual int AsInt
        {
            // PORTED_RVA: 0x8c97e14
            get
            {
                int v = 0;
                if (int.TryParse(Value, out v))
                {
                    return v;
                }
                return 0;
            }
            // PORTED_RVA: 0x8c97e48
            set
            {
                Value = value.ToString();
            }
        }

        public virtual float AsFloat
        {
            // PORTED_RVA: 0x8c97e84
            get
            {
                float v = 0f;
                if (float.TryParse(Value, out v))
                {
                    return v;
                }
                return 0f;
            }
            // PORTED_RVA: 0x8c97ebc
            set
            {
                Value = value.ToString();
            }
        }

        public virtual double AsDouble
        {
            // PORTED_RVA: 0x8c97ef8
            get
            {
                double v = 0.0;
                if (double.TryParse(Value, out v))
                {
                    return v;
                }
                return 0.0;
            }
            // PORTED_RVA: 0x8c97f2c
            set
            {
                Value = value.ToString();
            }
        }

        public virtual bool AsBool
        {
            // PORTED_RVA: 0x8c97f68
            get
            {
                bool v = false;
                if (bool.TryParse(Value, out v))
                {
                    return v;
                }
                return !string.IsNullOrEmpty(Value);
            }
            // PORTED_RVA: 0x8c97ff4
            set
            {
                Value = value ? "true" : "false";
            }
        }

        public virtual JSONArray AsArray
        {
            // PORTED_RVA: 0x8c9806c
            get { return this as JSONArray; }
        }

        public virtual JSONClass AsObject
        {
            // PORTED_RVA: 0x8c980e4
            get { return this as JSONClass; }
        }

        // PORTED_RVA: 0x8c9815c
        public static implicit operator JSONNode(string s)
        {
            return new JSONData(s);
        }

        // PORTED_RVA: 0x8c981b8
        public static implicit operator string(JSONNode d)
        {
            return (d == null) ? null : d.Value;
        }

        // PORTED_RVA: 0x8c981f4
        public static bool operator ==(JSONNode a, object b)
        {
            if (b == null && a is JSONLazyCreator)
            {
                return true;
            }
            return object.ReferenceEquals(a, b);
        }

        // PORTED_RVA: 0x8c9827c
        public static bool operator !=(JSONNode a, object b)
        {
            return !(a == b);
        }

        // PORTED_RVA: 0x8c98294
        public override bool Equals(object obj)
        {
            return object.ReferenceEquals(this, obj);
        }

        // PORTED_RVA: 0x8c982a0
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        // PORTED_RVA: 0x8c982a8
        internal static string Escape(string aText)
        {
            string result = "";
            foreach (char c in aText)
            {
                switch (c)
                {
                    case '\\': result += "\\\\"; break;
                    case '\"': result += "\\\""; break;
                    case '\n': result += "\\n"; break;
                    case '\r': result += "\\r"; break;
                    case '\t': result += "\\t"; break;
                    case '\b': result += "\\b"; break;
                    case '\f': result += "\\f"; break;
                    default: result += c; break;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8c984a0
        public static JSONNode Parse(string aJSON)
        {
            Stack<JSONNode> stack = new Stack<JSONNode>();
            JSONNode ctx = null;
            int i = 0;
            string Token = "";
            string TokenName = "";
            bool QuoteMode = false;
            while (i < aJSON.Length)
            {
                switch (aJSON[i])
                {
                    case '{':
                        if (QuoteMode)
                        {
                            Token += aJSON[i];
                            break;
                        }
                        stack.Push(new JSONClass());
                        if (ctx != null)
                        {
                            TokenName = TokenName.Trim();
                            if (ctx is JSONArray)
                            {
                                ctx.Add(stack.Peek());
                            }
                            else if (TokenName != "")
                            {
                                ctx.Add(TokenName, stack.Peek());
                            }
                        }
                        TokenName = "";
                        Token = "";
                        ctx = stack.Peek();
                        break;

                    case '[':
                        if (QuoteMode)
                        {
                            Token += aJSON[i];
                            break;
                        }
                        stack.Push(new JSONArray());
                        if (ctx != null)
                        {
                            TokenName = TokenName.Trim();
                            if (ctx is JSONArray)
                            {
                                ctx.Add(stack.Peek());
                            }
                            else if (TokenName != "")
                            {
                                ctx.Add(TokenName, stack.Peek());
                            }
                        }
                        TokenName = "";
                        Token = "";
                        ctx = stack.Peek();
                        break;

                    case '}':
                    case ']':
                        if (QuoteMode)
                        {
                            Token += aJSON[i];
                            break;
                        }
                        if (stack.Count == 0)
                        {
                            throw new Exception("JSON Parse: Too many closing brackets");
                        }
                        stack.Pop();
                        if (Token != "")
                        {
                            TokenName = TokenName.Trim();
                            if (ctx is JSONArray)
                            {
                                ctx.Add(Token);
                            }
                            else if (TokenName != "")
                            {
                                ctx.Add(TokenName, Token);
                            }
                        }
                        TokenName = "";
                        Token = "";
                        if (stack.Count > 0)
                        {
                            ctx = stack.Peek();
                        }
                        break;

                    case ':':
                        if (QuoteMode)
                        {
                            Token += aJSON[i];
                            break;
                        }
                        TokenName = Token;
                        Token = "";
                        break;

                    case '"':
                        QuoteMode ^= true;
                        break;

                    case ',':
                        if (QuoteMode)
                        {
                            Token += aJSON[i];
                            break;
                        }
                        if (Token != "")
                        {
                            if (ctx is JSONArray)
                            {
                                ctx.Add(Token);
                            }
                            else if (TokenName != "")
                            {
                                ctx.Add(TokenName, Token);
                            }
                        }
                        TokenName = "";
                        Token = "";
                        break;

                    case '\r':
                    case '\n':
                        break;

                    case ' ':
                    case '\t':
                        if (QuoteMode)
                        {
                            Token += aJSON[i];
                        }
                        break;

                    case '\\':
                        ++i;
                        if (QuoteMode)
                        {
                            char C = aJSON[i];
                            switch (C)
                            {
                                case 't': Token += "\t"; break;
                                case 'r': Token += "\r"; break;
                                case 'n': Token += "\n"; break;
                                case 'b': Token += "\b"; break;
                                case 'f': Token += "\f"; break;
                                case 'u':
                                    {
                                        string s = aJSON.Substring(i + 1, 4);
                                        Token += (char)int.Parse(s, NumberStyles.AllowHexSpecifier);
                                        i += 4;
                                        break;
                                    }
                                default: Token += C; break;
                            }
                        }
                        break;

                    default:
                        Token += aJSON[i];
                        break;
                }
                ++i;
            }
            if (QuoteMode)
            {
                throw new Exception("JSON Parse: Quotation marks seems to be messed up.");
            }
            return ctx;
        }

        // PORTED_RVA: 0x8c98c44
        public virtual void Serialize(BinaryWriter aWriter)
        {
        }

        // PORTED_RVA: 0x8c98c48
        public void SaveToStream(Stream aData)
        {
            BinaryWriter W = new BinaryWriter(aData);
            Serialize(W);
        }

        // PORTED_RVA: 0x8c98cc0
        public void SaveToCompressedStream(Stream aData)
        {
            throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
        }

        // PORTED_RVA: 0x8c98d0c
        public void SaveToCompressedFile(string aFileName)
        {
            throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
        }

        // PORTED_RVA: 0x8c98d58
        public string SaveToCompressedBase64()
        {
            throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
        }

        // PORTED_RVA: 0x8c98da4
        public void SaveToFile(string aFileName)
        {
            Directory.CreateDirectory(new FileInfo(aFileName).Directory.FullName);
            using (FileStream F = File.OpenWrite(aFileName))
            {
                SaveToStream(F);
            }
        }

        // PORTED_RVA: 0x8c98f28
        public string SaveToBase64()
        {
            using (MemoryStream stream = new MemoryStream())
            {
                SaveToStream(stream);
                stream.Position = 0;
                return Convert.ToBase64String(stream.ToArray());
            }
        }

        // PORTED_RVA: 0x8c990f4
        public static JSONNode Deserialize(BinaryReader aReader)
        {
            JSONBinaryTag type = (JSONBinaryTag)aReader.ReadByte();
            switch (type)
            {
                case JSONBinaryTag.Array:
                    {
                        int count = aReader.ReadInt32();
                        JSONArray tmp = new JSONArray();
                        for (int i = 0; i < count; i++)
                        {
                            tmp.Add(Deserialize(aReader));
                        }
                        return tmp;
                    }
                case JSONBinaryTag.Class:
                    {
                        int count = aReader.ReadInt32();
                        JSONClass tmp = new JSONClass();
                        for (int i = 0; i < count; i++)
                        {
                            string key = aReader.ReadString();
                            JSONNode val = Deserialize(aReader);
                            tmp.Add(key, val);
                        }
                        return tmp;
                    }
                case JSONBinaryTag.Value:
                    return new JSONData(aReader.ReadString());
                case JSONBinaryTag.IntValue:
                    return new JSONData(aReader.ReadInt32());
                case JSONBinaryTag.DoubleValue:
                    return new JSONData(aReader.ReadDouble());
                case JSONBinaryTag.BoolValue:
                    return new JSONData(aReader.ReadBoolean());
                case JSONBinaryTag.FloatValue:
                    return new JSONData(aReader.ReadSingle());
                default:
                    throw new Exception("Error deserializing JSON. Unknown tag: " + type);
            }
        }

        // PORTED_RVA: 0x8c99468
        public static JSONNode LoadFromCompressedFile(string aFileName)
        {
            throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
        }

        // PORTED_RVA: 0x8c994b4
        public static JSONNode LoadFromCompressedStream(Stream aData)
        {
            throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
        }

        // PORTED_RVA: 0x8c99500
        public static JSONNode LoadFromCompressedBase64(string aBase64)
        {
            throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
        }

        // PORTED_RVA: 0x8c9954c
        public static JSONNode LoadFromStream(Stream aData)
        {
            using (BinaryReader R = new BinaryReader(aData))
            {
                return Deserialize(R);
            }
        }

        // PORTED_RVA: 0x8c99694
        public static JSONNode LoadFromFile(string aFileName)
        {
            using (FileStream F = File.OpenRead(aFileName))
            {
                return LoadFromStream(F);
            }
        }

        // PORTED_RVA: 0x8c997b8
        public static JSONNode LoadFromBase64(string aBase64)
        {
            byte[] tmp = Convert.FromBase64String(aBase64);
            MemoryStream stream = new MemoryStream(tmp);
            stream.Position = 0;
            return LoadFromStream(stream);
        }

        // PORTED_RVA: 0x8c9986c
        public JSONNode()
        {
        }
    }
}

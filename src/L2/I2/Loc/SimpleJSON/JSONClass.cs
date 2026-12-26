// PORTED_CLASS: I2.Loc.SimpleJSON.JSONClass

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace I2.Loc.SimpleJSON
{
    public class JSONClass : JSONNode, IEnumerable
    {
        private Dictionary<string, JSONNode> m_Dict = new Dictionary<string, JSONNode>(StringComparer.Ordinal);

        public override JSONNode this[string aKey]
        {
            // PORTED_RVA: 0x8c9b2a4
            get
            {
                if (m_Dict.ContainsKey(aKey))
                {
                    return m_Dict[aKey];
                }
                return new JSONLazyCreator(this, aKey);
            }
            // PORTED_RVA: 0x8c9b3a8
            set
            {
                if (m_Dict.ContainsKey(aKey))
                {
                    m_Dict[aKey] = value;
                }
                else
                {
                    m_Dict.Add(aKey, value);
                }
            }
        }

        public override JSONNode this[int aIndex]
        {
            // PORTED_RVA: 0x8c9b474
            get
            {
                if (aIndex < 0 || aIndex >= m_Dict.Count)
                {
                    return null;
                }
                return m_Dict.ElementAt(aIndex).Value;
            }
            // PORTED_RVA: 0x8c9b514
            set
            {
                if (aIndex < 0 || aIndex >= m_Dict.Count)
                {
                    return;
                }
                string key = m_Dict.ElementAt(aIndex).Key;
                m_Dict[key] = value;
            }
        }

        public override int Count
        {
            // PORTED_RVA: 0x8c9b5f0
            get { return m_Dict.Count; }
        }

        // PORTED_RVA: 0x8c9b640
        public override void Add(string aKey, JSONNode aItem)
        {
            if (!string.IsNullOrEmpty(aKey))
            {
                if (m_Dict.ContainsKey(aKey))
                {
                    m_Dict[aKey] = aItem;
                }
                else
                {
                    m_Dict.Add(aKey, aItem);
                }
            }
            else
            {
                m_Dict.Add(Guid.NewGuid().ToString(), aItem);
            }
        }

        // PORTED_RVA: 0x8c9b77c
        public override JSONNode Remove(string aKey)
        {
            if (!m_Dict.ContainsKey(aKey))
            {
                return null;
            }
            JSONNode tmp = m_Dict[aKey];
            m_Dict.Remove(aKey);
            return tmp;
        }

        // PORTED_RVA: 0x8c9b840
        public override JSONNode Remove(int aIndex)
        {
            if (aIndex < 0 || aIndex >= m_Dict.Count)
            {
                return null;
            }
            KeyValuePair<string, JSONNode> item = m_Dict.ElementAt(aIndex);
            m_Dict.Remove(item.Key);
            return item.Value;
        }

        // PORTED_RVA: 0x8c9b91c
        public override JSONNode Remove(JSONNode aNode)
        {
            try
            {
                KeyValuePair<string, JSONNode> item = m_Dict.Where(k => k.Value == aNode).First();
                m_Dict.Remove(item.Key);
                return aNode;
            }
            catch
            {
                return null;
            }
        }

        public override IEnumerable<JSONNode> Childs
        {
            // PORTED_RVA: 0x8c9bae8
            get
            {
                foreach (KeyValuePair<string, JSONNode> N in m_Dict)
                {
                    yield return N.Value;
                }
            }
        }

        // PORTED_RVA: 0x8c9bb9c
        public IEnumerator GetEnumerator()
        {
            foreach (KeyValuePair<string, JSONNode> N in m_Dict)
            {
                yield return N;
            }
        }

        // PORTED_RVA: 0x8c9bc30
        public override string ToString()
        {
            string result = "{";
            foreach (KeyValuePair<string, JSONNode> N in m_Dict)
            {
                if (result.Length > 2)
                {
                    result += ", ";
                }
                result += "\"" + Escape(N.Key) + "\":" + N.Value;
            }
            result += "}";
            return result;
        }

        // PORTED_RVA: 0x8c9bf7c
        public override string ToString(string aPrefix)
        {
            string result = "{ ";
            foreach (KeyValuePair<string, JSONNode> N in m_Dict)
            {
                if (result.Length > 3)
                {
                    result += ", ";
                }
                result += "\n" + aPrefix + "   ";
                result += "\"" + Escape(N.Key) + "\" : " + N.Value.ToString(aPrefix + "   ");
            }
            result += "\n" + aPrefix + "}";
            return result;
        }

        // PORTED_RVA: 0x8c9c358
        public override void Serialize(BinaryWriter aWriter)
        {
            aWriter.Write((byte)JSONBinaryTag.Class);
            aWriter.Write(m_Dict.Count);
            foreach (string K in m_Dict.Keys)
            {
                aWriter.Write(K);
                m_Dict[K].Serialize(aWriter);
            }
        }

        // PORTED_RVA: 0x8c9c56c
        public JSONClass()
        {
        }
    }
}

// PORTED_CLASS: I2.Loc.SimpleJSON.JSONArray

using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace I2.Loc.SimpleJSON
{
    public class JSONArray : JSONNode, IEnumerable
    {
        private List<JSONNode> m_List = new List<JSONNode>();

        public override JSONNode this[int aIndex]
        {
            // PORTED_RVA: 0x8c9a120
            get
            {
                if (aIndex < 0 || aIndex >= m_List.Count)
                {
                    return new JSONLazyCreator(this);
                }
                return m_List[aIndex];
            }
            // PORTED_RVA: 0x8c9a20c
            set
            {
                if (aIndex < 0 || aIndex >= m_List.Count)
                {
                    m_List.Add(value);
                }
                else
                {
                    m_List[aIndex] = value;
                }
            }
        }

        public override JSONNode this[string aKey]
        {
            // PORTED_RVA: 0x8c9a31c
            get { return new JSONLazyCreator(this); }
            // PORTED_RVA: 0x8c9a374
            set { m_List.Add(value); }
        }

        public override int Count
        {
            // PORTED_RVA: 0x8c9a420
            get { return m_List.Count; }
        }

        // PORTED_RVA: 0x8c9a468
        public override void Add(string aKey, JSONNode aItem)
        {
            m_List.Add(aItem);
        }

        // PORTED_RVA: 0x8c9a514
        public override JSONNode Remove(int aIndex)
        {
            if (aIndex < 0 || aIndex >= m_List.Count)
            {
                return null;
            }
            JSONNode tmp = m_List[aIndex];
            m_List.RemoveAt(aIndex);
            return tmp;
        }

        // PORTED_RVA: 0x8c9a5c8
        public override JSONNode Remove(JSONNode aNode)
        {
            m_List.Remove(aNode);
            return aNode;
        }

        public override IEnumerable<JSONNode> Childs
        {
            // PORTED_RVA: 0x8c9a628
            get
            {
                foreach (JSONNode N in m_List)
                {
                    yield return N;
                }
            }
        }

        // PORTED_RVA: 0x8c9a6dc
        public IEnumerator GetEnumerator()
        {
            foreach (JSONNode N in m_List)
            {
                yield return N;
            }
        }

        // PORTED_RVA: 0x8c9a770
        public override string ToString()
        {
            string result = "[ ";
            foreach (JSONNode N in m_List)
            {
                if (result.Length > 2)
                {
                    result += ", ";
                }
                result += N.ToString();
            }
            result += " ]";
            return result;
        }

        // PORTED_RVA: 0x8c9a968
        public override string ToString(string aPrefix)
        {
            string result = "[ ";
            foreach (JSONNode N in m_List)
            {
                if (result.Length > 3)
                {
                    result += ", ";
                }
                result += "\n" + aPrefix + "   ";
                result += N.ToString(aPrefix + "   ");
            }
            result += "\n" + aPrefix + "]";
            return result;
        }

        // PORTED_RVA: 0x8c9abe8
        public override void Serialize(BinaryWriter aWriter)
        {
            aWriter.Write((byte)JSONBinaryTag.Array);
            aWriter.Write(m_List.Count);
            for (int i = 0; i < m_List.Count; i++)
            {
                m_List[i].Serialize(aWriter);
            }
        }

        // PORTED_RVA: 0x8c9acc4
        public JSONArray()
        {
        }
    }
}

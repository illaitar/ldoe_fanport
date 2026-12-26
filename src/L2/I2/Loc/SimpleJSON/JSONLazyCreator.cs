// PORTED_CLASS: I2.Loc.SimpleJSON.JSONLazyCreator

namespace I2.Loc.SimpleJSON
{
    internal class JSONLazyCreator : JSONNode
    {
        private JSONNode m_Node;
        private string m_Key;

        // PORTED_RVA: 0x8c9a1cc
        public JSONLazyCreator(JSONNode aNode)
        {
            m_Node = aNode;
            m_Key = null;
        }

        // PORTED_RVA: 0x8c9b364
        public JSONLazyCreator(JSONNode aNode, string aKey)
        {
            m_Node = aNode;
            m_Key = aKey;
        }

        // PORTED_RVA: 0x8c9d0f8
        private void Set(JSONNode aVal)
        {
            if (m_Key == null)
            {
                m_Node.Add(aVal);
            }
            else
            {
                m_Node.Add(m_Key, aVal);
            }
            m_Node = null;
        }

        public override JSONNode this[int aIndex]
        {
            // PORTED_RVA: 0x8c9d154
            get { return new JSONLazyCreator(this); }
            // PORTED_RVA: 0x8c9d1ac
            set
            {
                JSONArray tmp = new JSONArray();
                tmp.Add(value);
                Set(tmp);
            }
        }

        public override JSONNode this[string aKey]
        {
            // PORTED_RVA: 0x8c9d22c
            get { return new JSONLazyCreator(this, aKey); }
            // PORTED_RVA: 0x8c9d294
            set
            {
                JSONClass tmp = new JSONClass();
                tmp.Add(aKey, value);
                Set(tmp);
            }
        }

        // PORTED_RVA: 0x8c9d31c
        public override void Add(JSONNode aItem)
        {
            JSONArray tmp = new JSONArray();
            tmp.Add(aItem);
            Set(tmp);
        }

        // PORTED_RVA: 0x8c9d39c
        public override void Add(string aKey, JSONNode aItem)
        {
            JSONClass tmp = new JSONClass();
            tmp.Add(aKey, aItem);
            Set(tmp);
        }

        // PORTED_RVA: 0x8c9d424
        public static bool operator ==(JSONLazyCreator a, object b)
        {
            if (b == null)
            {
                return true;
            }
            return object.ReferenceEquals(a, b);
        }

        // PORTED_RVA: 0x8c9d434
        public static bool operator !=(JSONLazyCreator a, object b)
        {
            if (b == null)
            {
                return false;
            }
            return !object.ReferenceEquals(a, b);
        }

        // PORTED_RVA: 0x8c9d444
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return true;
            }
            return object.ReferenceEquals(this, obj);
        }

        // PORTED_RVA: 0x8c9d454
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        // PORTED_RVA: 0x8c9d45c
        public override string ToString()
        {
            return "";
        }

        // PORTED_RVA: 0x8c9d49c
        public override string ToString(string aPrefix)
        {
            return "";
        }

        public override int AsInt
        {
            // PORTED_RVA: 0x8c9d4dc
            get
            {
                JSONData tmp = new JSONData(0);
                Set(tmp);
                return 0;
            }
            // PORTED_RVA: 0x8c9d558
            set
            {
                JSONData tmp = new JSONData(value);
                Set(tmp);
            }
        }

        public override float AsFloat
        {
            // PORTED_RVA: 0x8c9d5d8
            get
            {
                JSONData tmp = new JSONData(0.0f);
                Set(tmp);
                return 0.0f;
            }
            // PORTED_RVA: 0x8c9d654
            set
            {
                JSONData tmp = new JSONData(value);
                Set(tmp);
            }
        }

        public override double AsDouble
        {
            // PORTED_RVA: 0x8c9d6d4
            get
            {
                JSONData tmp = new JSONData(0.0);
                Set(tmp);
                return 0.0;
            }
            // PORTED_RVA: 0x8c9d750
            set
            {
                JSONData tmp = new JSONData(value);
                Set(tmp);
            }
        }

        public override bool AsBool
        {
            // PORTED_RVA: 0x8c9d7d0
            get
            {
                JSONData tmp = new JSONData(false);
                Set(tmp);
                return false;
            }
            // PORTED_RVA: 0x8c9d84c
            set
            {
                JSONData tmp = new JSONData(value);
                Set(tmp);
            }
        }

        public override JSONArray AsArray
        {
            // PORTED_RVA: 0x8c9d8cc
            get
            {
                JSONArray tmp = new JSONArray();
                Set(tmp);
                return tmp;
            }
        }

        public override JSONClass AsObject
        {
            // PORTED_RVA: 0x8c9d92c
            get
            {
                JSONClass tmp = new JSONClass();
                Set(tmp);
                return tmp;
            }
        }
    }
}

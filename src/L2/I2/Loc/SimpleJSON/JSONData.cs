// PORTED_CLASS: I2.Loc.SimpleJSON.JSONData

using System.IO;

namespace I2.Loc.SimpleJSON
{
    public class JSONData : JSONNode
    {
        private string m_Data;

        public override string Value
        {
            // PORTED_RVA: 0x8c9cc48
            get { return m_Data; }
            // PORTED_RVA: 0x8c9cc50
            set { m_Data = value; }
        }

        // PORTED_RVA: 0x8c9cc58
        public JSONData(string aData)
        {
            m_Data = aData;
        }

        // PORTED_RVA: 0x8c9cc88
        public JSONData(float aData)
        {
            AsFloat = aData;
        }

        // PORTED_RVA: 0x8c9ccc0
        public JSONData(double aData)
        {
            AsDouble = aData;
        }

        // PORTED_RVA: 0x8c9ccf8
        public JSONData(bool aData)
        {
            AsBool = aData;
        }

        // PORTED_RVA: 0x8c9cd30
        public JSONData(int aData)
        {
            AsInt = aData;
        }

        // PORTED_RVA: 0x8c9cd68
        public override string ToString()
        {
            return "\"" + Escape(m_Data) + "\"";
        }

        // PORTED_RVA: 0x8c9cdc4
        public override string ToString(string aPrefix)
        {
            return "\"" + Escape(m_Data) + "\"";
        }

        // PORTED_RVA: 0x8c9ce20
        public override void Serialize(BinaryWriter aWriter)
        {
            JSONData tmp = new JSONData("");

            tmp.AsInt = AsInt;
            if (tmp.m_Data == m_Data)
            {
                aWriter.Write((byte)JSONBinaryTag.IntValue);
                aWriter.Write(AsInt);
                return;
            }

            tmp.AsFloat = AsFloat;
            if (tmp.m_Data == m_Data)
            {
                aWriter.Write((byte)JSONBinaryTag.FloatValue);
                aWriter.Write(AsFloat);
                return;
            }

            tmp.AsDouble = AsDouble;
            if (tmp.m_Data == m_Data)
            {
                aWriter.Write((byte)JSONBinaryTag.DoubleValue);
                aWriter.Write(AsDouble);
                return;
            }

            tmp.AsBool = AsBool;
            if (tmp.m_Data == m_Data)
            {
                aWriter.Write((byte)JSONBinaryTag.BoolValue);
                aWriter.Write(AsBool);
                return;
            }

            aWriter.Write((byte)JSONBinaryTag.Value);
            aWriter.Write(m_Data);
        }
    }
}

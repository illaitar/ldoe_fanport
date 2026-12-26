// PORTED_CLASS: LibNoise.Unity.Operator.Curve
using System.Collections.Generic;
using UnityEngine;

namespace LibNoise.Unity.Operator
{
    public class Curve : ModuleBase
    {
        private List<KeyValuePair<double, double>> m_data = new List<KeyValuePair<double, double>>();

        public int ControlPointCount
        {
            // PORTED_RVA: 0x510a7c8
            get => m_data.Count;
        }

        public List<KeyValuePair<double, double>> ControlPoints
        {
            // PORTED_RVA: 0x510a810
            get => m_data;
        }

        // PORTED_RVA: 0x510a668
        public Curve()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510a6f0
        public Curve(ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
        }

        // PORTED_RVA: 0x510a818
        public void Add(double input, double output)
        {
            KeyValuePair<double, double> kvp = new KeyValuePair<double, double>(input, output);
            if (!m_data.Contains(kvp))
            {
                m_data.Add(kvp);
            }
            m_data.Sort((KeyValuePair<double, double> lhs, KeyValuePair<double, double> rhs) => lhs.Key.CompareTo(rhs.Key));
        }

        // PORTED_RVA: 0x510a9fc
        public void Clear()
        {
            m_data.Clear();
        }

        // PORTED_RVA: 0x510aa4c
        public override double GetValue(double x, double y, double z)
        {
            double smv = m_modules[0].GetValue(x, y, z);
            int ip;
            for (ip = 0; ip < m_data.Count; ip++)
            {
                if (smv < m_data[ip].Key)
                {
                    break;
                }
            }
            int i0 = Mathf.Clamp(ip - 2, 0, m_data.Count - 1);
            int i1 = Mathf.Clamp(ip - 1, 0, m_data.Count - 1);
            int i2 = Mathf.Clamp(ip, 0, m_data.Count - 1);
            int i3 = Mathf.Clamp(ip + 1, 0, m_data.Count - 1);
            if (i1 == i2)
            {
                return m_data[i1].Value;
            }
            double ip0 = m_data[i1].Value;
            double ip1 = m_data[i2].Value;
            double a = (smv - ip0) / (ip1 - ip0);
            return Utils.InterpolateCubic(m_data[i0].Value, m_data[i1].Value, m_data[i2].Value, m_data[i3].Value, a);
        }
    }
}

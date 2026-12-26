// PORTED_CLASS: LibNoise.Unity.Operator.Terrace
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LibNoise.Unity.Operator
{
    public class Terrace : ModuleBase
    {
        private List<double> m_data = new List<double>();
        private bool m_inverted;

        public int ControlPointCount
        {
            // PORTED_RVA: 0x510c670
            get => m_data.Count;
        }

        public List<double> ControlPoints
        {
            // PORTED_RVA: 0x510c6b8
            get => m_data;
        }

        public bool IsInverted
        {
            // PORTED_RVA: 0x510c6c0
            get => m_inverted;
            // PORTED_RVA: 0x510c6c8
            set => m_inverted = value;
        }

        // PORTED_RVA: 0x510c4f8
        public Terrace()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510c580
        public Terrace(bool inverted, ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
            IsInverted = inverted;
        }

        // PORTED_RVA: 0x510c6d0
        public void Add(double input)
        {
            if (!m_data.Contains(input))
            {
                m_data.Add(input);
            }
            m_data.Sort((double lhs, double rhs) => lhs.CompareTo(rhs));
        }

        // PORTED_RVA: 0x510c87c
        public void Clear()
        {
            m_data.Clear();
        }

        // PORTED_RVA: 0x510c8cc
        public void Generate(int steps)
        {
            if (steps < 2)
            {
                throw new ArgumentException();
            }
            Clear();
            double ts = 2.0 / (steps - 1.0);
            double cv = -1.0;
            for (int i = 0; i < steps; i++)
            {
                Add(cv);
                cv += ts;
            }
        }

        // PORTED_RVA: 0x510c958
        public override double GetValue(double x, double y, double z)
        {
            double smv = m_modules[0].GetValue(x, y, z);
            int ip;
            for (ip = 0; ip < m_data.Count; ip++)
            {
                if (smv < m_data[ip])
                {
                    break;
                }
            }
            int i0 = Mathf.Clamp(ip - 1, 0, m_data.Count - 1);
            int i1 = Mathf.Clamp(ip, 0, m_data.Count - 1);
            if (i0 == i1)
            {
                return m_data[i1];
            }
            double v0 = m_data[i0];
            double v1 = m_data[i1];
            double a = (smv - v0) / (v1 - v0);
            if (m_inverted)
            {
                a = 1.0 - a;
                double t = v0;
                v0 = v1;
                v1 = t;
            }
            a *= a;
            return Utils.InterpolateLinear(v0, v1, a);
        }
    }
}

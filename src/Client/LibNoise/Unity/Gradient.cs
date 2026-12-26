// PORTED_CLASS: LibNoise.Unity.Gradient
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LibNoise.Unity
{
    public struct Gradient
    {
        private List<KeyValuePair<double, Color>> m_data;
        private bool m_inverted;
        private static Gradient _empty;
        private static Gradient _terrain;
        private static Gradient _grayscale;

        // PORTED_RVA: 0x5106bdc
        static Gradient()
        {
            _terrain.m_data = new List<KeyValuePair<double, Color>>();
            _terrain.m_data.Add(new KeyValuePair<double, Color>(-1.0, new Color(0f, 0f, 128f)));
            _terrain.m_data.Add(new KeyValuePair<double, Color>(-0.2, new Color(32f, 64f, 128f)));
            _terrain.m_data.Add(new KeyValuePair<double, Color>(-0.04, new Color(64f, 96f, 192f)));
            _terrain.m_data.Add(new KeyValuePair<double, Color>(-0.02, new Color(192f, 192f, 128f)));
            _terrain.m_data.Add(new KeyValuePair<double, Color>(0.0, new Color(0f, 192f, 0f)));
            _terrain.m_data.Add(new KeyValuePair<double, Color>(0.25, new Color(192f, 192f, 0f)));
            _terrain.m_data.Add(new KeyValuePair<double, Color>(0.5, new Color(160f, 96f, 64f)));
            _terrain.m_data.Add(new KeyValuePair<double, Color>(0.75, new Color(128f, 255f, 255f)));
            _terrain.m_data.Add(new KeyValuePair<double, Color>(1.0, new Color(255f, 255f, 255f)));
            _terrain.m_inverted = false;

            _grayscale.m_data = new List<KeyValuePair<double, Color>>();
            _grayscale.m_data.Add(new KeyValuePair<double, Color>(-1.0, Color.black));
            _grayscale.m_data.Add(new KeyValuePair<double, Color>(1.0, Color.white));
            _grayscale.m_inverted = false;

            _empty.m_data = new List<KeyValuePair<double, Color>>();
            _empty.m_data.Add(new KeyValuePair<double, Color>(-1.0, Color.clear));
            _empty.m_data.Add(new KeyValuePair<double, Color>(1.0, Color.clear));
            _empty.m_inverted = false;
        }

        public Color this[double position]
        {
            // PORTED_RVA: 0x5107ad4
            get
            {
                int i = 0;
                for (i = 0; i < m_data.Count; i++)
                {
                    if (position < m_data[i].Key)
                    {
                        break;
                    }
                }
                int i0 = Mathf.Clamp(i - 1, 0, m_data.Count - 1);
                int i1 = Mathf.Clamp(i, 0, m_data.Count - 1);
                if (i0 == i1)
                {
                    return m_data[i1].Value;
                }
                double ip0 = m_data[i0].Key;
                double ip1 = m_data[i1].Key;
                double a = (position - ip0) / (ip1 - ip0);
                if (m_inverted)
                {
                    a = 1.0 - a;
                }
                return Color.Lerp(m_data[i0].Value, m_data[i1].Value, (float)a);
            }
            // PORTED_RVA: 0x5107ca4
            set
            {
                for (int i = 0; i < m_data.Count; i++)
                {
                    if (m_data[i].Key == position)
                    {
                        m_data.RemoveAt(i);
                        break;
                    }
                }
                m_data.Add(new KeyValuePair<double, Color>(position, value));
                m_data.Sort((KeyValuePair<double, Color> lhs, KeyValuePair<double, Color> rhs) => lhs.Key.CompareTo(rhs.Key));
            }
        }

        public bool IsInverted
        {
            // PORTED_RVA: 0x5107f58
            get => m_inverted;
            // PORTED_RVA: 0x5107f60
            set => m_inverted = value;
        }

        public static Gradient Empty
        {
            // PORTED_RVA: 0x5107f68
            get => _empty;
        }

        public static Gradient Grayscale
        {
            // PORTED_RVA: 0x5107fc0
            get => _grayscale;
        }

        public static Gradient Terrain
        {
            // PORTED_RVA: 0x5108018
            get => _terrain;
        }

        // PORTED_RVA: 0x5107664
        public Gradient(Color color)
        {
            m_data = new List<KeyValuePair<double, Color>>();
            m_data.Add(new KeyValuePair<double, Color>(-1.0, color));
            m_data.Add(new KeyValuePair<double, Color>(1.0, color));
            m_inverted = false;
        }

        // PORTED_RVA: 0x510788c
        public Gradient(Color start, Color end)
        {
            m_data = new List<KeyValuePair<double, Color>>();
            m_data.Add(new KeyValuePair<double, Color>(-1.0, start));
            m_data.Add(new KeyValuePair<double, Color>(1.0, end));
            m_inverted = false;
        }

        // PORTED_RVA: 0x5108070
        public void Clear()
        {
            m_data.Clear();
            m_data.Add(new KeyValuePair<double, Color>(0.0, Color.clear));
            m_data.Add(new KeyValuePair<double, Color>(1.0, Color.clear));
        }

        // PORTED_RVA: 0x5108240
        public void Invert()
        {
            throw new NotImplementedException();
        }
    }
}

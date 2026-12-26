// PORTED_CLASS: LibNoise.Unity.ModuleBase
using System;
using System.Xml.Serialization;
using UnityEngine;

namespace LibNoise.Unity
{
    public abstract class ModuleBase : IDisposable
    {
        protected ModuleBase[] m_modules;
        [XmlIgnore]
        private bool m_disposed;

        public virtual ModuleBase this[int index]
        {
            // PORTED_RVA: 0x51083c0
            get
            {
                if (index < 0 || index >= m_modules.Length)
                {
                    throw new ArgumentOutOfRangeException();
                }
                if (m_modules[index] == null)
                {
                    throw new ArgumentNullException();
                }
                return m_modules[index];
            }
            // PORTED_RVA: 0x5108448
            set
            {
                if (index < 0 || index >= m_modules.Length)
                {
                    throw new ArgumentOutOfRangeException();
                }
                if (value == null)
                {
                    throw new ArgumentNullException();
                }
                m_modules[index] = value;
            }
        }

        public int SourceModuleCount
        {
            // PORTED_RVA: 0x5108514
            get => (m_modules == null) ? 0 : m_modules.Length;
        }

        public bool IsDisposed
        {
            // PORTED_RVA: 0x5108564
            get => m_disposed;
        }

        // PORTED_RVA: 0x5108344
        protected ModuleBase(int count)
        {
            if (count > 0)
            {
                m_modules = new ModuleBase[count];
            }
        }

        public abstract double GetValue(double x, double y, double z);

        // PORTED_RVA: 0x510852c
        public double GetValue(Vector3 coordinate)
        {
            return GetValue(coordinate.x, coordinate.y, coordinate.z);
        }

        // PORTED_RVA: 0x5108544
        public double GetValue(ref Vector3 coordinate)
        {
            return GetValue(coordinate.x, coordinate.y, coordinate.z);
        }

        // PORTED_RVA: 0x510856c
        public void Dispose()
        {
            if (!m_disposed)
            {
                m_disposed = Disposing();
            }
            GC.SuppressFinalize(this);
        }

        // PORTED_RVA: 0x51085e4
        protected virtual bool Disposing()
        {
            if (m_modules != null)
            {
                for (int i = 0; i < m_modules.Length; i++)
                {
                    m_modules[i].Dispose();
                    m_modules[i] = null;
                }
                m_modules = null;
            }
            return true;
        }
    }
}

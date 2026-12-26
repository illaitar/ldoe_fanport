// PORTED_CLASS: LibNoise.Unity.Noise2D
using System;
using System.Xml.Serialization;
using UnityEngine;

namespace LibNoise.Unity
{
    public class Noise2D : IDisposable
    {
        public const double South = -90d;
        public const double North = 90d;
        public const double West = -180d;
        public const double East = 180d;
        public const double AngleMin = -180d;
        public const double AngleMax = 180d;
        public const double Left = -1d;
        public const double Right = 1d;
        public const double Top = -1d;
        public const double Bottom = 1d;
        private int m_width;
        private int m_height;
        private float m_borderValue = float.NaN;
        private float[,] m_data;
        private ModuleBase m_generator;
        [XmlIgnore]
        private bool m_disposed;

        public float this[int x, int y]
        {
            // PORTED_RVA: 0x510875c
            get
            {
                if ((x < 0 && x >= m_width) || (y < 0 && y >= m_height))
                {
                    throw new ArgumentOutOfRangeException();
                }
                return m_data[x, y];
            }
            // PORTED_RVA: 0x51087fc
            set
            {
                if ((x < 0 && x >= m_width) || (y < 0 && y >= m_height))
                {
                    throw new ArgumentOutOfRangeException();
                }
                m_data[x, y] = value;
            }
        }

        public float Border
        {
            // PORTED_RVA: 0x510889c
            get => m_borderValue;
            // PORTED_RVA: 0x51088a4
            set => m_borderValue = value;
        }

        public ModuleBase Generator
        {
            // PORTED_RVA: 0x51088ac
            get => m_generator;
            // PORTED_RVA: 0x51088b4
            set => m_generator = value;
        }

        public int Height
        {
            // PORTED_RVA: 0x51088bc
            get => m_height;
        }

        public int Width
        {
            // PORTED_RVA: 0x51088c4
            get => m_width;
        }

        public bool IsDisposed
        {
            // PORTED_RVA: 0x510964c
            get => m_disposed;
        }

        // PORTED_RVA: 0x5108678
        protected Noise2D()
        {
        }

        // PORTED_RVA: 0x5108688
        public Noise2D(int size)
            : this(size, size, null)
        {
        }

        // PORTED_RVA: 0x5108748
        public Noise2D(int size, ModuleBase generator)
            : this(size, size, generator)
        {
        }

        // PORTED_RVA: 0x5108754
        public Noise2D(int width, int height)
            : this(width, height, null)
        {
        }

        // PORTED_RVA: 0x5108694
        public Noise2D(int width, int height, ModuleBase generator)
        {
            m_generator = generator;
            m_width = width;
            m_height = height;
            m_data = new float[width, height];
        }

        // PORTED_RVA: 0x51088cc
        public void Clear()
        {
            Clear(0f);
        }

        // PORTED_RVA: 0x51088d4
        public void Clear(float value)
        {
            for (int x = 0; x < m_width; x++)
            {
                for (int y = 0; y < m_height; y++)
                {
                    m_data[x, y] = value;
                }
            }
        }

        // PORTED_RVA: 0x510895c
        private double GenerateCylindrical(double angle, double height)
        {
            double x = Math.Cos(angle * Utils.DegToRad);
            double y = height;
            double z = Math.Sin(angle * Utils.DegToRad);
            return m_generator.GetValue(x, y, z);
        }

        // PORTED_RVA: 0x51089fc
        public void GenerateCylindrical(double angleMin, double angleMax, double heightMin, double heightMax)
        {
            if (angleMax <= angleMin || heightMax <= heightMin || m_generator == null)
            {
                throw new ArgumentException();
            }
            double ae = angleMax - angleMin;
            double he = heightMax - heightMin;
            double ad = ae / m_width;
            double hd = he / m_height;
            double acur = angleMin;
            for (int x = 0; x < m_width; x++)
            {
                double hcur = heightMin;
                for (int y = 0; y < m_height; y++)
                {
                    m_data[x, y] = (float)GenerateCylindrical(acur, hcur);
                    hcur += hd;
                }
                acur += ad;
            }
        }

        // PORTED_RVA: 0x5108b38
        private double GeneratePlanar(double x, double y)
        {
            return m_generator.GetValue(x, 0.0, y);
        }

        // PORTED_RVA: 0x5108b5c
        public void GeneratePlanar(double left, double right, double top, double bottom)
        {
            GeneratePlanar(left, right, top, bottom, false);
        }

        // PORTED_RVA: 0x5108b64
        public void GeneratePlanar(double left, double right, double top, double bottom, bool seamless)
        {
            if (right <= left || bottom <= top || m_generator == null)
            {
                throw new ArgumentException();
            }
            double xe = right - left;
            double ze = bottom - top;
            double xd = xe / m_width;
            double zd = ze / m_height;
            double xc = left;
            for (int x = 0; x < m_width; x++)
            {
                double zc = top;
                for (int y = 0; y < m_height; y++)
                {
                    float fv;
                    if (!seamless)
                    {
                        fv = (float)GeneratePlanar(xc, zc);
                    }
                    else
                    {
                        double swv = GeneratePlanar(xc, zc);
                        double sev = GeneratePlanar(xc + xe, zc);
                        double nwv = GeneratePlanar(xc, zc + ze);
                        double nev = GeneratePlanar(xc + xe, zc + ze);
                        double xb = 1.0 - ((xc - left) / xe);
                        double zb = 1.0 - ((zc - top) / ze);
                        double z0 = Utils.InterpolateLinear(swv, sev, xb);
                        double z1 = Utils.InterpolateLinear(nwv, nev, xb);
                        fv = (float)Utils.InterpolateLinear(z0, z1, zb);
                    }
                    m_data[x, y] = fv;
                    zc += zd;
                }
                xc += xd;
            }
        }

        // PORTED_RVA: 0x5108e28
        private double GenerateSpherical(double lat, double lon)
        {
            double r = Math.Cos(Utils.DegToRad * lat);
            return m_generator.GetValue(r * Math.Cos(Utils.DegToRad * lon), Math.Sin(Utils.DegToRad * lat), r * Math.Sin(Utils.DegToRad * lon));
        }

        // PORTED_RVA: 0x5108eec
        public void GenerateSpherical(double south, double north, double west, double east)
        {
            if (east <= west || north <= south || m_generator == null)
            {
                throw new ArgumentException();
            }
            double loe = east - west;
            double lae = north - south;
            double lod = loe / m_width;
            double lad = lae / m_height;
            double locur = west;
            for (int x = 0; x < m_width; x++)
            {
                double lacur = south;
                for (int y = 0; y < m_height; y++)
                {
                    m_data[x, y] = (float)GenerateSpherical(lacur, locur);
                    lacur += lad;
                }
                locur += lod;
            }
        }

        // PORTED_RVA: 0x5109028
        public Texture2D GetNormalMap(float scale)
        {
            Texture2D texture = new Texture2D(m_width, m_height);
            Color[] pixels = new Color[m_width * m_height];
            for (int y = 0; y < m_height; y++)
            {
                for (int x = 0; x < m_width; x++)
                {
                    Vector3 normX = Vector3.zero;
                    Vector3 normY = Vector3.zero;
                    Vector3 normalVector = new Vector3(0f, 0f, 1f);
                    if (x > 0 && y > 0 && x < m_width - 1 && y < m_height - 1)
                    {
                        normX = new Vector3((m_data[x - 1, y] - m_data[x + 1, y]) / 2f * scale, 0f, 1f);
                        normY = new Vector3(0f, (m_data[x, y - 1] - m_data[x, y + 1]) / 2f * scale, 1f);
                        normalVector = normX + normY;
                        normalVector.Normalize();
                        Vector3 texVector = Vector3.zero;
                        texVector.x = (normalVector.x + 1f) / 2f;
                        texVector.y = (normalVector.y + 1f) / 2f;
                        texVector.z = (normalVector.z + 1f) / 2f;
                        pixels[x + y * m_height] = new Color(texVector.x, texVector.y, texVector.z, 1f);
                    }
                    else
                    {
                        normalVector.Normalize();
                        Vector3 texVector = Vector3.zero;
                        texVector.x = (normalVector.x + 1f) / 2f;
                        texVector.y = (normalVector.y + 1f) / 2f;
                        texVector.z = (normalVector.z + 1f) / 2f;
                        pixels[x + y * m_height] = new Color(texVector.x, texVector.y, texVector.z, 1f);
                    }
                }
            }
            texture.SetPixels(pixels);
            return texture;
        }

        // PORTED_RVA: 0x51093b4
        public Texture2D GetTexture()
        {
            return GetTexture(Gradient.Grayscale);
        }

        // PORTED_RVA: 0x5109458
        public Texture2D GetTexture(Gradient gradient)
        {
            return GetTexture(ref gradient);
        }

        // PORTED_RVA: 0x5109478
        public Texture2D GetTexture(ref Gradient gradient)
        {
            Texture2D texture = new Texture2D(m_width, m_height);
            Color[] pixels = new Color[m_width * m_height];
            int id = 0;
            for (int y = 0; y < m_height; y++)
            {
                for (int x = 0; x < m_width; x++)
                {
                    float sample;
                    if (!float.IsNaN(m_borderValue) && (x == 0 || x == m_width - 1 || y == 0 || y == m_height - 1))
                    {
                        sample = m_borderValue;
                    }
                    else
                    {
                        sample = m_data[x, y];
                    }
                    pixels[id++] = gradient[sample];
                }
            }
            texture.SetPixels(pixels);
            return texture;
        }

        // PORTED_RVA: 0x5109654
        public void Dispose()
        {
            if (!m_disposed)
            {
                m_disposed = Disposing();
            }
            GC.SuppressFinalize(this);
        }

        // PORTED_RVA: 0x51096cc
        protected virtual bool Disposing()
        {
            if (m_data != null)
            {
                m_data = null;
            }
            m_width = 0;
            m_height = 0;
            return true;
        }
    }
}

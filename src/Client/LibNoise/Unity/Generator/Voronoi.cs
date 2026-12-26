// PORTED_CLASS: LibNoise.Unity.Generator.Voronoi
using System;

namespace LibNoise.Unity.Generator
{
    public class Voronoi : ModuleBase
    {
        private double m_displacement = 1.0;
        private double m_frequency = 1.0;
        private int m_seed;
        private bool m_distance;

        public double Displacement
        {
            // PORTED_RVA: 0x510e608
            get => m_displacement;
            // PORTED_RVA: 0x510e610
            set => m_displacement = value;
        }

        public double Frequency
        {
            // PORTED_RVA: 0x510e618
            get => m_frequency;
            // PORTED_RVA: 0x510e620
            set => m_frequency = value;
        }

        public int Seed
        {
            // PORTED_RVA: 0x510e628
            get => m_seed;
            // PORTED_RVA: 0x510e630
            set => m_seed = value;
        }

        public bool UseDistance
        {
            // PORTED_RVA: 0x510e638
            get => m_distance;
            // PORTED_RVA: 0x510e640
            set => m_distance = value;
        }

        // PORTED_RVA: 0x510e544
        public Voronoi()
            : base(0)
        {
        }

        // PORTED_RVA: 0x510e58c
        public Voronoi(double frequency, double displacement, int seed, bool distance)
            : base(0)
        {
            Frequency = frequency;
            Displacement = displacement;
            Seed = seed;
            UseDistance = distance;
        }

        // PORTED_RVA: 0x510e648
        public override double GetValue(double x, double y, double z)
        {
            x *= m_frequency;
            y *= m_frequency;
            z *= m_frequency;
            int xi = (x > 0.0) ? (int)x : ((int)x - 1);
            int yi = (y > 0.0) ? (int)y : ((int)y - 1);
            int zi = (z > 0.0) ? (int)z : ((int)z - 1);
            double md = 2147483647.0;
            double xc = 0.0;
            double yc = 0.0;
            double zc = 0.0;
            for (int zcu = zi - 2; zcu <= zi + 2; zcu++)
            {
                for (int ycu = yi - 2; ycu <= yi + 2; ycu++)
                {
                    for (int xcu = xi - 2; xcu <= xi + 2; xcu++)
                    {
                        double xp = xcu + Utils.ValueNoise3D(xcu, ycu, zcu, m_seed);
                        double yp = ycu + Utils.ValueNoise3D(xcu, ycu, zcu, m_seed + 1);
                        double zp = zcu + Utils.ValueNoise3D(xcu, ycu, zcu, m_seed + 2);
                        double xd = xp - x;
                        double yd = yp - y;
                        double zd = zp - z;
                        double d = xd * xd + yd * yd + zd * zd;
                        if (d < md)
                        {
                            md = d;
                            xc = xp;
                            yc = yp;
                            zc = zp;
                        }
                    }
                }
            }
            double v;
            if (m_distance)
            {
                double xd = xc - x;
                double yd = yc - y;
                double zd = zc - z;
                v = (Math.Sqrt(xd * xd + yd * yd + zd * zd) * Utils.Sqrt3) - 1.0;
            }
            else
            {
                v = 0.0;
            }
            return v + (m_displacement * Utils.ValueNoise3D((int)Math.Floor(xc), (int)Math.Floor(yc), (int)Math.Floor(zc), 0));
        }
    }
}

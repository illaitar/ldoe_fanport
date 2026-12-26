// PORTED_CLASS: LibNoise.Unity.Operator.Turbulence
using LibNoise.Unity.Generator;

namespace LibNoise.Unity.Operator
{
    public class Turbulence : ModuleBase
    {
        private const double X0 = 0.189422607421875d;
        private const double Y0 = 0.99371337890625d;
        private const double Z0 = 0.4781646728515625d;
        private const double X1 = 0.4046478271484375d;
        private const double Y1 = 0.276611328125d;
        private const double Z1 = 0.9230499267578125d;
        private const double X2 = 0.82122802734375d;
        private const double Y2 = 0.1710968017578125d;
        private const double Z2 = 0.6842803955078125d;
        private double m_power = 1.0;
        private Perlin m_xDistort;
        private Perlin m_yDistort;
        private Perlin m_zDistort;

        public double Frequency
        {
            // PORTED_RVA: 0x510cf3c
            get => m_xDistort.Frequency;
            // PORTED_RVA: 0x510cf54
            set
            {
                m_xDistort.Frequency = value;
                m_yDistort.Frequency = value;
                m_zDistort.Frequency = value;
            }
        }

        public double Power
        {
            // PORTED_RVA: 0x510cf88
            get => m_power;
            // PORTED_RVA: 0x510cf90
            set => m_power = value;
        }

        public int Roughness
        {
            // PORTED_RVA: 0x510cf98
            get => m_xDistort.OctaveCount;
            // PORTED_RVA: 0x510cfb0
            set
            {
                m_xDistort.OctaveCount = value;
                m_yDistort.OctaveCount = value;
                m_zDistort.OctaveCount = value;
            }
        }

        public int Seed
        {
            // PORTED_RVA: 0x510d014
            get => m_xDistort.Seed;
            // PORTED_RVA: 0x510d02c
            set
            {
                m_xDistort.Seed = value;
                m_yDistort.Seed = value + 1;
                m_zDistort.Seed = value + 2;
            }
        }

        // PORTED_RVA: 0x510ccbc
        public Turbulence()
            : base(1)
        {
            m_xDistort = new Perlin();
            m_yDistort = new Perlin();
            m_zDistort = new Perlin();
        }

        // PORTED_RVA: 0x510cdcc
        public Turbulence(double power, ModuleBase input)
            : this(new Perlin(), new Perlin(), new Perlin(), power, input)
        {
        }

        // PORTED_RVA: 0x510ce6c
        public Turbulence(Perlin x, Perlin y, Perlin z, double power, ModuleBase input)
            : base(1)
        {
            m_xDistort = x;
            m_yDistort = y;
            m_zDistort = z;
            m_modules[0] = input;
            Power = power;
        }

        // PORTED_RVA: 0x510d068
        public override double GetValue(double x, double y, double z)
        {
            double xd = x + (m_xDistort.GetValue(x + X0, y + Y0, z + Z0) * m_power);
            double yd = y + (m_yDistort.GetValue(x + X1, y + Y1, z + Z1) * m_power);
            double zd = z + (m_zDistort.GetValue(x + X2, y + Y2, z + Z2) * m_power);
            return m_modules[0].GetValue(xd, yd, zd);
        }
    }
}

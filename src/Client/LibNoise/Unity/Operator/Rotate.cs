// PORTED_CLASS: LibNoise.Unity.Operator.Rotate
using System;

namespace LibNoise.Unity.Operator
{
    public class Rotate : ModuleBase
    {
        private double m_x;
        private double m_x1Matrix;
        private double m_x2Matrix;
        private double m_x3Matrix;
        private double m_y;
        private double m_y1Matrix;
        private double m_y2Matrix;
        private double m_y3Matrix;
        private double m_z;
        private double m_z1Matrix;
        private double m_z2Matrix;
        private double m_z3Matrix;

        public double X
        {
            // PORTED_RVA: 0x510bbc4
            get => m_x;
            // PORTED_RVA: 0x510bbcc
            set => SetAngles(value, m_y, m_z);
        }

        public double Y
        {
            // PORTED_RVA: 0x510bbd8
            get => m_y;
            // PORTED_RVA: 0x510bbe0
            set => SetAngles(m_x, value, m_z);
        }

        public double Z
        {
            // PORTED_RVA: 0x510bbf8
            get => m_x;
            // PORTED_RVA: 0x510bc00
            set => SetAngles(m_x, m_y, value);
        }

        // PORTED_RVA: 0x510b9cc
        public Rotate()
            : base(1)
        {
            SetAngles(0.0, 0.0, 0.0);
        }

        // PORTED_RVA: 0x510bb28
        public Rotate(double x, double y, double z, ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
            SetAngles(x, y, z);
        }

        // PORTED_RVA: 0x510b9f4
        private void SetAngles(double x, double y, double z)
        {
            double xc = Math.Cos(x * Utils.DegToRad);
            double yc = Math.Cos(y * Utils.DegToRad);
            double zc = Math.Cos(z * Utils.DegToRad);
            double xs = Math.Sin(x * Utils.DegToRad);
            double ys = Math.Sin(y * Utils.DegToRad);
            double zs = Math.Sin(z * Utils.DegToRad);
            m_x1Matrix = ys * xs * zs + yc * zc;
            m_y1Matrix = xc * zs;
            m_z1Matrix = ys * zc - yc * xs * zs;
            m_x2Matrix = ys * xs * zc - yc * zs;
            m_y2Matrix = xc * zc;
            m_z2Matrix = -yc * xs * zc - ys * zs;
            m_x3Matrix = -ys * xc;
            m_y3Matrix = xs;
            m_z3Matrix = yc * xc;
            m_x = x;
            m_y = y;
            m_z = z;
        }

        // PORTED_RVA: 0x510bc18
        public override double GetValue(double x, double y, double z)
        {
            double nx = (m_x1Matrix * x) + (m_y1Matrix * y) + (m_z1Matrix * z);
            double ny = (m_x2Matrix * x) + (m_y2Matrix * y) + (m_z2Matrix * z);
            double nz = (m_x3Matrix * x) + (m_y3Matrix * y) + (m_z3Matrix * z);
            return m_modules[0].GetValue(nx, ny, nz);
        }
    }
}

// PORTED_CLASS: LibNoise.Unity.Generator.Billow
using System;
using UnityEngine;

namespace LibNoise.Unity.Generator
{
    public class Billow : ModuleBase
    {
        private double m_frequency = 1.0;
        private double m_lacunarity = 2.0;
        private QualityMode m_quality = QualityMode.Medium;
        private int m_octaveCount = 6;
        private double m_persistence = 0.5;
        private int m_seed;

        public double Frequency
        {
            // PORTED_RVA: 0x510d2d4
            get => m_frequency;
            // PORTED_RVA: 0x510d2dc
            set => m_frequency = value;
        }

        public double Lacunarity
        {
            // PORTED_RVA: 0x510d2e4
            get => m_lacunarity;
            // PORTED_RVA: 0x510d2ec
            set => m_lacunarity = value;
        }

        public QualityMode Quality
        {
            // PORTED_RVA: 0x510d2f4
            get => m_quality;
            // PORTED_RVA: 0x510d2fc
            set => m_quality = value;
        }

        public int OctaveCount
        {
            // PORTED_RVA: 0x510d304
            get => m_octaveCount;
            // PORTED_RVA: 0x510d2b8
            set => m_octaveCount = Mathf.Clamp(value, 1, Utils.OctavesMaximum);
        }

        public double Persistence
        {
            // PORTED_RVA: 0x510d30c
            get => m_persistence;
            // PORTED_RVA: 0x510d314
            set => m_persistence = value;
        }

        public int Seed
        {
            // PORTED_RVA: 0x510d31c
            get => m_seed;
            // PORTED_RVA: 0x510d324
            set => m_seed = value;
        }

        // PORTED_RVA: 0x510d1a0
        public Billow()
            : base(0)
        {
        }

        // PORTED_RVA: 0x510d200
        public Billow(double frequency, double lacunarity, double persistence, int octaves, int seed, QualityMode quality)
            : base(0)
        {
            Frequency = frequency;
            Lacunarity = lacunarity;
            OctaveCount = octaves;
            Persistence = persistence;
            Seed = seed;
            Quality = quality;
        }

        // PORTED_RVA: 0x510d32c
        public override double GetValue(double x, double y, double z)
        {
            double value = 0.0;
            double signal = 0.0;
            double curp = 1.0;
            x *= m_frequency;
            y *= m_frequency;
            z *= m_frequency;
            for (int i = 0; i < m_octaveCount; i++)
            {
                double nx = Utils.MakeInt32Range(x);
                double ny = Utils.MakeInt32Range(y);
                double nz = Utils.MakeInt32Range(z);
                long seed = (m_seed + i) & 0xffffffffL;
                signal = Utils.GradientCoherentNoise3D(nx, ny, nz, seed, m_quality);
                signal = 2.0 * Math.Abs(signal) - 1.0;
                value += signal * curp;
                x *= m_lacunarity;
                y *= m_lacunarity;
                z *= m_lacunarity;
                curp *= m_persistence;
            }
            return value + 0.5;
        }
    }
}

// PORTED_CLASS: LibNoise.Unity.Generator.RiggedMultifractal
using System;
using UnityEngine;

namespace LibNoise.Unity.Generator
{
    public class RiggedMultifractal : ModuleBase
    {
        private double m_frequency = 1.0;
        private double m_lacunarity = 2.0;
        private QualityMode m_quality = QualityMode.Medium;
        private int m_octaveCount = 6;
        private int m_seed;
        private double[] m_weights = new double[Utils.OctavesMaximum];

        public double Frequency
        {
            // PORTED_RVA: 0x510e090
            get => m_frequency;
            // PORTED_RVA: 0x510e098
            set => m_frequency = value;
        }

        public double Lacunarity
        {
            // PORTED_RVA: 0x510e0a0
            get => m_lacunarity;
            // PORTED_RVA: 0x510e06c
            set
            {
                m_lacunarity = value;
                UpdateWeights();
            }
        }

        public QualityMode Quality
        {
            // PORTED_RVA: 0x510e0a8
            get => m_quality;
            // PORTED_RVA: 0x510e0b0
            set => m_quality = value;
        }

        public int OctaveCount
        {
            // PORTED_RVA: 0x510e0b8
            get => m_octaveCount;
            // PORTED_RVA: 0x510e074
            set => m_octaveCount = Mathf.Clamp(value, 1, Utils.OctavesMaximum);
        }

        public int Seed
        {
            // PORTED_RVA: 0x510e0c0
            get => m_seed;
            // PORTED_RVA: 0x510e0c8
            set => m_seed = value;
        }

        // PORTED_RVA: 0x510de24
        public RiggedMultifractal()
            : base(0)
        {
            UpdateWeights();
        }

        // PORTED_RVA: 0x510df78
        public RiggedMultifractal(double frequency, double lacunarity, int octaves, int seed, QualityMode quality)
            : base(0)
        {
            Frequency = frequency;
            Lacunarity = lacunarity;
            OctaveCount = octaves;
            Seed = seed;
            Quality = quality;
        }

        // PORTED_RVA: 0x510dec8
        private void UpdateWeights()
        {
            double f = 1.0;
            for (int i = 0; i < Utils.OctavesMaximum; i++)
            {
                m_weights[i] = Math.Pow(f, -1.0);
                f *= m_lacunarity;
            }
        }

        // PORTED_RVA: 0x510e0d0
        public override double GetValue(double x, double y, double z)
        {
            x *= m_frequency;
            y *= m_frequency;
            z *= m_frequency;
            double signal = 0.0;
            double value = 0.0;
            double weight = 1.0;
            double offset = 1.0;
            double gain = 2.0;
            for (int i = 0; i < m_octaveCount; i++)
            {
                double nx = Utils.MakeInt32Range(x);
                double ny = Utils.MakeInt32Range(y);
                double nz = Utils.MakeInt32Range(z);
                long seed = (m_seed + i) & 0x7fffffff;
                signal = Utils.GradientCoherentNoise3D(nx, ny, nz, seed, m_quality);
                signal = Math.Abs(signal);
                signal = offset - signal;
                signal *= signal;
                signal *= weight;
                weight = signal * gain;
                if (weight > 1.0)
                {
                    weight = 1.0;
                }
                if (weight < 0.0)
                {
                    weight = 0.0;
                }
                value += signal * m_weights[i];
                x *= m_lacunarity;
                y *= m_lacunarity;
                z *= m_lacunarity;
            }
            return (value * 1.25) - 1.0;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SpreadAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SpreadAmount : Amount
    {
        public const double MaximalQuantile = 0.999d;
        private const double _minimalQuantile = 0.001d;
        private const double _normalQuantileScale = 4.91d;
        private const double _normalQuantileExponent = 0.14d;
        private static readonly double _highQuantileScore;
        private readonly double _median;
        private readonly double _sigma;

        public double Low
        {
            // PORTED_RVA: 0x47e734c
            get;
        }

        public double High
        {
            // PORTED_RVA: 0x47e7354
            get;
        }

        public double Mean
        {
            // PORTED_RVA: 0x47e735c
            get;
        }

        public bool IsValid
        {
            // PORTED_RVA: 0x47e7364
            get => IsValidBounds(Low, High);
        }

        // PORTED_RVA: 0x47e7910
        static SpreadAmount()
        {
            _highQuantileScore = StandardNormalQuantile(0.9);
        }

        // PORTED_RVA: 0x47e740c
        public SpreadAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Low = descrNode.GetDouble("low");
            High = descrNode.GetDouble("high");
            Mean = MeanOf(Low, High);
            if (!IsValid || High <= Low)
            {
                _median = Math.Max(Low, 0.0);
                return;
            }
            _median = Math.Sqrt(High * Low);
            _sigma = SigmaOf(Low, High);
        }

        // PORTED_RVA: 0x47e75a0
        public static double MeanOf(double low, double high)
        {
            if (low < high && IsValidBounds(low, high))
            {
                double sigma = SigmaOf(low, high);
                return Math.Sqrt(low * high) * Math.Exp(sigma * sigma * 0.5);
            }
            return Math.Max(low, 0.0);
        }

        // PORTED_RVA: 0x47e7760
        public double ValueAt(double quantile)
        {
            if (_sigma <= 0.0 || double.IsNaN(quantile) || double.IsInfinity(quantile))
            {
                return _median;
            }

            double clamped = Math.Min(Math.Max(quantile, _minimalQuantile), MaximalQuantile);
            return _median * Math.Exp(_sigma * StandardNormalQuantile(clamped));
        }

        // PORTED_RVA: 0x47e78f0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return ValueAt(UnityEngine.Random.value);
        }

        // PORTED_RVA: 0x47e73e4
        private static bool IsValidBounds(double low, double high)
        {
            return !double.IsInfinity(high) && low <= high && low > 0.0;
        }

        // PORTED_RVA: 0x47e76c0
        private static double SigmaOf(double low, double high)
        {
            return Math.Log(high / low) / (_highQuantileScore + _highQuantileScore);
        }

        // PORTED_RVA: 0x47e7854
        private static double StandardNormalQuantile(double probability)
        {
            return (Math.Pow(probability, _normalQuantileExponent) - Math.Pow(1.0 - probability, _normalQuantileExponent)) * _normalQuantileScale;
        }
    }
}

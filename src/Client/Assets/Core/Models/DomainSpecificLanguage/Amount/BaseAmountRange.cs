// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.BaseAmountRange
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public abstract class BaseAmountRange : Amount, IRangeAmount, IMultipleProxyAmount, IAmount, ITyped
    {
        private readonly List<Range> _excludedRanges;
        private readonly string _random;
        private readonly List<(double, double)> _validRanges;

        // PORTED_RVA: 0x47c853c
        public IAmount Min { get; }

        // PORTED_RVA: 0x47c8544
        public IAmount Max { get; }

        // PORTED_RVA: 0x47c854c
        public IEnumerable<IAmount> Amounts => GetAmounts();

        // PORTED_RVA: 0x47c85d0
        protected BaseAmountRange(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Min = BuildTyped<IAmount>(descrNode.GetValue("min", (object)0));
            Max = BuildTyped<IAmount>(descrNode.GetValue("max", (object)0));
            _random = descrNode.GetString("random", string.Empty);
            _excludedRanges = descrNode.GetNodeList("excluded_ranges").Select(raw => new Range(raw)).ToList();
            _validRanges = new List<(double, double)>(_excludedRanges.Count);
        }

        // PORTED_RVA: 0x47c898c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return RandomValueWithCuttings(entity, arguments);
        }

        // PORTED_RVA: 0x47c8990
        private double RandomValueWithCuttings(IEntity entity, IArguments arguments)
        {
            double min = Min.Generate(entity, arguments);
            double max = Max.Generate(entity, arguments);
            if (Math.Abs(max - min) < 1e-05)
            {
                return min;
            }
            _validRanges.Clear();
            _validRanges.AddRange(GetValidRanges(min, max, _excludedRanges, entity, arguments));
            double totalLength = _validRanges.Sum(range => range.Item2 - range.Item1);
            double randomValue = GetRandomValue(entity, totalLength, _random);
            for (int i = 0; i < _validRanges.Count; i++)
            {
                (double start, double end) = _validRanges[i];
                double length = end - start;
                if (randomValue < length)
                {
                    return start + randomValue;
                }
                randomValue -= length;
            }
            return min;
        }

        // PORTED_RVA: 0x47c8550
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return Min;
            yield return Max;
            foreach (Range range in _excludedRanges)
            {
                yield return range.Min;
                yield return range.Max;
            }
        }

        protected abstract IEnumerable<(double, double)> GetValidRanges(double min, double max, List<Range> excludedRanges, IEntity entity, IArguments arguments);

        protected abstract double GetRandomValue(IEntity entity, double totalLength, string randomId);
    }
}

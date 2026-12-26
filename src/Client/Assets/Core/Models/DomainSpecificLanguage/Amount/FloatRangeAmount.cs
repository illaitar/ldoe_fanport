// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.FloatRangeAmount
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class FloatRangeAmount : BaseAmountRange
    {
        // PORTED_RVA: 0x47d2148
        public FloatRangeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d214c
        protected override double GetRandomValue(IEntity entity, double totalLength, string randomId)
        {
            if (string.IsNullOrEmpty(randomId))
            {
                return UnityEngine.Random.Range(0f, (float)totalLength);
            }
            return entity.Context.Player.RandomModels[randomId].FromRange(0f, (float)totalLength);
        }

        // PORTED_RVA: 0x47d22e8
        protected override IEnumerable<(double, double)> GetValidRanges(double min, double max, List<Range> excludedRanges, IEntity entity, IArguments arguments)
        {
            if (excludedRanges.Count == 0)
            {
                yield return (min, max);
                yield break;
            }
            double current = min;
            IOrderedEnumerable<(double, double)> ordered = excludedRanges
                .Where(range => range.Requirement.Check(entity, arguments))
                .Select(range => (range.Min.Generate(entity, arguments), range.Max.Generate(entity, arguments)))
                .OrderBy(range => range.Item1);
            foreach ((double start, double end) in ordered)
            {
                if (start > max)
                {
                    yield break;
                }
                if (start > current)
                {
                    yield return (current, start);
                }
                current = Math.Max(current, end);
            }
            if (current < max)
            {
                yield return (current, max);
            }
        }
    }
}

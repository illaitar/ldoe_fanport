// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.IntRangeAmount
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class IntRangeAmount : BaseAmountRange
    {
        // PORTED_RVA: 0x47d4504
        public IntRangeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d4508
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return Convert.ToInt32(base.OnGenerate(entity, arguments));
        }

        // PORTED_RVA: 0x47d4594
        protected override double GetRandomValue(IEntity entity, double totalLength, string randomId)
        {
            if (string.IsNullOrEmpty(randomId))
            {
                return UnityEngine.Random.Range(0, (int)totalLength);
            }
            return entity.Context.Player.RandomModels[randomId].FromRange(0, (int)totalLength);
        }

        // PORTED_RVA: 0x47d4754
        protected override IEnumerable<(double, double)> GetValidRanges(double min, double max, List<Range> excludedRanges, IEntity entity, IArguments arguments)
        {
            max += 1.0;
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
                current = Math.Max(current, end + 1.0);
            }
            if (current < max)
            {
                yield return (current, max);
            }
        }
    }
}

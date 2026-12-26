// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.HealerTsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Healer;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class HealerTsAmount : Amount
    {
        // PORTED_RVA: 0x47d3718
        public HealerTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d371c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IPlayerHealerModel>("healer").LastTs;
        }
    }
}

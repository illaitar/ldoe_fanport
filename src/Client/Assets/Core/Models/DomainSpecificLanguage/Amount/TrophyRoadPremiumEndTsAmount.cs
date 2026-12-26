// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.TrophyRoadPremiumEndTsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class TrophyRoadPremiumEndTsAmount : Amount
    {
        // PORTED_RVA: 0x47ebfb4
        public TrophyRoadPremiumEndTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47ebfbc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.TrophyRoad.GetRawPremiumData().Item3 * 0.001;
        }
    }
}

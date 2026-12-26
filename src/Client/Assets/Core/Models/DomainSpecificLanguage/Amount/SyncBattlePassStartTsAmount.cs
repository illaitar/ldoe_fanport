// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncBattlePassStartTsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncBattlePassStartTsAmount : Amount
    {
        // PORTED_RVA: 0x47e99d8
        public SyncBattlePassStartTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47e99e0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return ((Player)entity).Context.SyncModels.BattlePassModel.Description.StartTs / 1000L;
        }
    }
}

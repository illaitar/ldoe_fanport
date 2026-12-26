// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.BestiaryRewardsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.Bestiary;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class BestiaryRewardsAmount : Amount
    {
        // PORTED_RVA: 0x47c95ac
        public BestiaryRewardsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47c95b0
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return entity.Context.Player.EventModelStorage.GetModel<BestiaryModel>("animals_bestiary").GeRewardsCount();
        }
    }
}

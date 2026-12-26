// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddPetPerkReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddPetPerkReward : WorkbenchInventoryStackReward
    {
        private readonly string _perk;

        // PORTED_RVA: 0x46d32cc
        public AddPetPerkReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _perk = descrNode.GetString("perk", "");
        }

        // PORTED_RVA: 0x46d335c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            GetInventoryStack<PetInventoryStack>(arguments).AddPerk(_perk);
            return new EmptyRewardResult(Type);
        }
    }
}

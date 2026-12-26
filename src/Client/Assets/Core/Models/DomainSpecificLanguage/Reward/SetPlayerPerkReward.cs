// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetPlayerPerkReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerPerks;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetPlayerPerkReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _slot;
        private readonly string _perk;

        // PORTED_RVA: 0x4726114
        public SetPlayerPerkReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _slot = descrNode.GetString("slot", string.Empty);
            _perk = descrNode.GetString("perk", string.Empty);
        }

        // PORTED_RVA: 0x47261e4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<PlayerPerkSlots>("perk_slots")[_slot].SetPerk(entity, _perk);
            return new EmptyRewardResult(Type);
        }
    }
}

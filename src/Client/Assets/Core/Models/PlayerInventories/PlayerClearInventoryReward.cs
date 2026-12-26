// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerClearInventoryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerClearInventoryReward : Reward
    {
        private readonly string _inventory;

        // PORTED_RVA: 0x5c9c2a0
        public PlayerClearInventoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
        }

        // PORTED_RVA: 0x5c9c330
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            entity.Context.Player.PlayerInventories.Get(_inventory).ClearCells();
            return new EmptyRewardResult(Type);
        }
    }
}

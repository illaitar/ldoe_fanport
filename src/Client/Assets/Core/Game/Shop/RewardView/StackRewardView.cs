// PORTED_CLASS: Assets.Core.Game.Shop.RewardView.StackRewardView
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Shop.RewardView
{
    public class StackRewardView : RewardView
    {
        private readonly string _stackId;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x48bef38
        public StackRewardView(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stackId = descrNode.GetString("stack", string.Empty);
            _amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x48bf0bc
        public override SingleRewardInfo GetSingleRewardInfo(Player player)
        {
            InventoryStackView view = player.References.InventoryStackViews[_stackId];
            return new SingleRewardInfo(
                view.Id,
                view.Sprite,
                _amount.Generate(player),
                view.Name,
                view.Description);
        }
    }
}

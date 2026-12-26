// PORTED_CLASS: Assets.Core.Game.Shop.RewardView.ResourceRewardView
using System.Collections.Generic;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Shop.RewardView
{
    public class ResourceRewardView : RewardView
    {
        private readonly string _resourceId;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x48be7b4
        public ResourceRewardView(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resourceId = descrNode.GetString("resource", string.Empty);
            _amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x48be9c4
        public override SingleRewardInfo GetSingleRewardInfo(Player player)
        {
            ResourceViewDescription view = player.Context.References.ResourceViewDescriptions[_resourceId];
            return new SingleRewardInfo(
                view.Id,
                view.Icon,
                _amount.Generate(player),
                view.Name,
                view.Description,
                view.Material,
                true,
                view.AmountFormatter);
        }
    }
}

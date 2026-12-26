// PORTED_CLASS: Assets.Core.Game.Shop.RewardView.SyncResourceRewardView
using System.Collections.Generic;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Shop.RewardView
{
    public class SyncResourceRewardView : RewardView
    {
        private readonly string _resourceId;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x48bf220
        public SyncResourceRewardView(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resourceId = descrNode.GetString("resource", string.Empty);
            _amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x48bf3a4
        public override SingleRewardInfo GetSingleRewardInfo(Player player)
        {
            ServerResourceViewDescription view = player.Context.References.ServerResourceViewDescriptions[_resourceId];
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

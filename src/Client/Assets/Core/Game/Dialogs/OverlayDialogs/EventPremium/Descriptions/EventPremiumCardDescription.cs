// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions.EventPremiumCardDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Packs.Logic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions
{
    public sealed class EventPremiumCardDescription : Description
    {
        public string TitleTerm { get; }
        public EventPremiumProfitDescription Profit { get; }
        public EventPremiumRewardsDescription Rewards { get; }
        public EventPremiumRewardsDescription AdditionalRewards { get; }
        public Dictionary<string, ShopPackLogicViewDescription> Logics { get; }
        public bool GetLogicsFromPack { get; }
        public bool ShowVipPoints { get; }

        // PORTED_RVA: 0x4f925ec
        public EventPremiumCardDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TitleTerm = descrNode.GetString("title_term", string.Empty);
            ShowVipPoints = descrNode.GetBool("show_vip_points", false);

            IDictionary<string, object> profitNode = descrNode.TryGetNode("profit");
            if (profitNode != null)
            {
                Profit = new EventPremiumProfitDescription(profitNode);
            }

            IDictionary<string, object> rewardsNode = descrNode.TryGetNode("rewards");
            if (rewardsNode != null)
            {
                Rewards = new EventPremiumRewardsDescription(rewardsNode);
            }

            IDictionary<string, object> additionalRewardsNode = descrNode.TryGetNode("additional_rewards");
            if (additionalRewardsNode != null)
            {
                AdditionalRewards = new EventPremiumRewardsDescription(additionalRewardsNode);
            }

            IDictionary<string, object> logicsNode = descrNode.TryGetNode("logics");
            Logics = logicsNode != null
                ? BuildTypedDictionaryDescription<ShopPackLogicViewDescription>(logicsNode)
                : new Dictionary<string, ShopPackLogicViewDescription>();

            GetLogicsFromPack = descrNode.GetBool("get_logics_from_pack", false);
        }

        // PORTED_RVA: 0x4f8f958
        public (ProfitVisibilityState, ProfitLayoutState) GetProfitStates(IEntity entity)
        {
            if (Profit == null)
            {
                return (ProfitVisibilityState.Disabled, ProfitLayoutState.SingleText);
            }

            return (ProfitVisibilityState.Enabled, Profit.SecondaryProfit.GetLayoutState(entity));
        }
    }
}

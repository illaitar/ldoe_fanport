// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.ZombieHunting.ZombieHuntingRewardsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders;
using Extensions;

namespace Client.Game.Dialogs.OverlayDialogs.ZombieHunting
{
    public class ZombieHuntingRewardsDescription : Description
    {
        // PORTED_RVA: 0x5122044
        public string FirstCurrencyId { get; }

        // PORTED_RVA: 0x512204c
        public string FirstCurrencyBuyPackId { get; }

        // PORTED_RVA: 0x5122054
        public string SecondCurrencyId { get; }

        // PORTED_RVA: 0x512205c
        public string SecondCurrencyBuyPackId { get; }

        // PORTED_RVA: 0x5122064
        public string PremiumPackId { get; }

        // PORTED_RVA: 0x512206c
        public string EventModelId { get; }

        // PORTED_RVA: 0x5122074
        public IRewardsInfoProvider PremiumRewardsProvider { get; }

        // PORTED_RVA: 0x512207c
        public List<ZombieHuntingCardDescription> CardDescriptions { get; }

        // PORTED_RVA: 0x5122084
        public IReward OpenReward { get; }

        // PORTED_RVA: 0x512208c
        public ZombieHuntingRewardsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FirstCurrencyId = descrNode.GetString("first_currency_id", "");
            FirstCurrencyBuyPackId = descrNode.GetString("first_currency_buy_pack_id", "");
            SecondCurrencyId = descrNode.GetString("second_currency_id", "");
            SecondCurrencyBuyPackId = descrNode.GetString("second_currency_buy_pack_id", "");
            PremiumPackId = descrNode.GetString("premium_pack_id", "");
            EventModelId = descrNode.GetString("event_model_id", "");
            PremiumRewardsProvider = BuildTypedDescription<IRewardsInfoProvider>(descrNode.GetNode("premium_rewards_provider"));

            IList<IDictionary<string, object>> cardNodes = descrNode.GetNodeList("card_descriptions");
            CardDescriptions = new List<ZombieHuntingCardDescription>(cardNodes.Count);
            foreach (IDictionary<string, object> cardNode in cardNodes)
            {
                CardDescriptions.Add(new ZombieHuntingCardDescription(string.Empty, cardNode));
            }

            OpenReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("open_reward"));
        }
    }
}

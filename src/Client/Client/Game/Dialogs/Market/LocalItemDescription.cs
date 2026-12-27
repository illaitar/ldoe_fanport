// PORTED_CLASS: Client.Game.Dialogs.Market.LocalItemDescription
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Client.Game.Dialogs.Market
{
    public sealed class LocalItemDescription : ItemDescription
    {
        // PORTED_RVA: 0x51297c4
        public override IReward BuyReward { get; }

        // PORTED_RVA: 0x51297cc
        public double Price { get; }

        // PORTED_RVA: 0x51297d4
        public LocalItemDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            BuyReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("buy_reward"));
            Price = descrNode.GetDouble("price", 0.0);
        }

        // PORTED_RVA: 0x512989c
        public override double GetPrice(GameManager manager)
        {
            return Price;
        }
    }
}

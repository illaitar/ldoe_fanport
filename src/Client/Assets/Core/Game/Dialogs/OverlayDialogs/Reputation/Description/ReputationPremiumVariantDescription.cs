// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description.ReputationPremiumVariantDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description
{
    public sealed class ReputationPremiumVariantDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f6dcec
        public string BuyTerm { get; }

        // PORTED_RVA: 0x4f6dcf4
        public string BuyIcon { get; }

        // PORTED_RVA: 0x4f6dcfc
        public ILabel ShopPackId { get; }

        // PORTED_RVA: 0x4f6d9fc
        public ReputationPremiumVariantDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BuyTerm = descrNode.GetString("buy_term", string.Empty);
            BuyIcon = descrNode.GetString("buy_icon", string.Empty);
            ShopPackId = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("shop_pack_id"));
        }
    }
}

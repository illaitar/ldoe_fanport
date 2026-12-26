// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.ShopButtonDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class ShopButtonDescription : Description.Description
    {
        // PORTED_RVA: 0x5f36050
        public bool ShowShopButton { get; }
        // PORTED_RVA: 0x5f36058
        public string ShopButtonTerm { get; }
        // PORTED_RVA: 0x5f36060
        public string DefaultIconId { get; }
        // PORTED_RVA: 0x5f36068
        public ILabel DialogIdLabel { get; }
        // PORTED_RVA: 0x5f36070
        public ILabel DialogParamsLabel { get; }
        // PORTED_RVA: 0x5f36078
        public IReward ShopButtonReward { get; }

        // PORTED_RVA: 0x5f36080
        public ShopButtonDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShowShopButton = descrNode.GetBool("show_shop_button", false);
            ShopButtonTerm = descrNode.GetString("shop_button_term", string.Empty);
            DefaultIconId = descrNode.GetString("shop_button_default_icon_id", string.Empty);
            DialogIdLabel = BuildTypedDescription<ILabel>(descrNode.TryGetNode("shop_button_dialog_id_label"));
            DialogParamsLabel = BuildTypedDescription<ILabel>(descrNode.TryGetNode("shop_button_dialog_pack_id_label"));
            ShopButtonReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("shop_button_reward"));
        }
    }
}

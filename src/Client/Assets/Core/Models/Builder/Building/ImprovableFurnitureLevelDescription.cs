// PORTED_CLASS: Assets.Core.Models.Builder.Building.ImprovableFurnitureLevelDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class ImprovableFurnitureLevelDescription
    {
        // PORTED_RVA: 0x5eeec94
        public IPrice UpgradePrice { get; }

        // PORTED_RVA: 0x5eeec9c
        public int AdditionalItems { get; }

        // PORTED_RVA: 0x5eeeca4
        public string UpgradeShopPackId { get; }

        // PORTED_RVA: 0x5eeecac
        public string UpgradeParamsId { get; }

        // PORTED_RVA: 0x5eeea60
        public ImprovableFurnitureLevelDescription(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> priceNode = descrNode.TryGetNode("upgrade_price");
            UpgradePrice = FactoryManager.Factory.Build<IPrice>(priceNode.GetString("type", string.Empty), priceNode);
            AdditionalItems = descrNode.GetInt("additional_items", 0);
            UpgradeShopPackId = descrNode.GetString("upgrade_shop_pack_id", string.Empty);
            UpgradeParamsId = descrNode.GetString("upgrade_params_id", string.Empty);
        }
    }
}

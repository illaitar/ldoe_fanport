// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.InventoriesGetterContainer
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class InventoriesGetterContainer : Description.Description, IInventoriesGetterContainer, IDescription, IIdentified
    {
        // PORTED_RVA: 0x4745674
        public IInventoriesGetter InventoriesGetter { get; }

        // PORTED_RVA: 0x474567c
        public InventoriesGetterContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InventoriesGetter = BuildTypedDescription<IInventoriesGetter>(descrNode);
        }
    }
}

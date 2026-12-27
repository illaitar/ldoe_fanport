// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.PetsSortRuleDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoriesSorters;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets
{
    public class PetsSortRuleDescription : Description
    {
        // PORTED_RVA: 0x4eea570
        public string LabelTerm { get; }

        // PORTED_RVA: 0x4eea578
        public IInventoriesSorter InventoriesSorter { get; }

        // PORTED_RVA: 0x4ee9944
        public PetsSortRuleDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            LabelTerm = descrNode.GetString("label_term", string.Empty);
            IDictionary<string, object> orderBy = descrNode.TryGetNode("order_by");
            InventoriesSorter = FactoryManager.Factory.Build<IInventoriesSorter>(orderBy.GetString("type", string.Empty), orderBy);
        }
    }
}

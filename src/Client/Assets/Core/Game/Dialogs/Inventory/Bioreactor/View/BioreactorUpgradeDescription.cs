// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.View.BioreactorUpgradeDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor.View
{
    public sealed class BioreactorUpgradeDescription
    {
        public readonly string CollectionId;
        public readonly string DescriptionPanelTerm;
        public readonly string BioreactorItemLockTerm;
        public readonly string BioreactorItemFullTerm;

        // PORTED_RVA: 0x515f4f4
        public BioreactorUpgradeDescription(IDictionary<string, object> descrNode)
        {
            DescriptionPanelTerm = descrNode.GetString("description_panel_term", string.Empty);
            CollectionId = descrNode.GetString("collection_id", string.Empty);
            BioreactorItemLockTerm = descrNode.GetString("bioreactor_item_lock_term", string.Empty);
            BioreactorItemFullTerm = descrNode.GetString("bioreactor_item_full_term", string.Empty);
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemSetTooltipBuilder
namespace Assets.Core.Game.Battle.Gui.Tooltips.Factory
{
    public class InventoryItemSetTooltipBuilder
    {
        private readonly global::Client.Models.References.References _references;

        // PORTED_RVA: 0x4c8df74
        public InventoryItemSetTooltipBuilder(global::Client.Models.References.References references)
        {
            _references = references;
        }

        // PORTED_RVA: 0x4c8dfa4
        public string Build(global::Models.Model.InventoryItem.IInventoryItemDescription itemDescription)
        {
            global::Assets.Core.Models.Sync.SyncInventoryItemViewDescription viewDescription = _references.SyncInventoryItemViewDescriptions[itemDescription.Id];
            if (string.IsNullOrEmpty(viewDescription.AdditionalDescription))
            {
                return string.Empty;
            }

            string format = global::I2.Loc.LocalizationManager.GetTermTranslation(viewDescription.AdditionalDescription);
            return string.Format(format, GetRadArmorSet(itemDescription));
        }

        // PORTED_RVA: 0x4c8e128
        private string GetRadArmorSet(global::Models.Model.InventoryItem.IInventoryItemDescription item)
        {
            global::Models.Model.InventoryItemSetDescription.IInventoryItemSetDescription itemSet = item.InventoryItemSet;
            if (itemSet == null)
            {
                return string.Empty;
            }

            return itemSet.Stats.RadArmor.ToString();
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.Factory.InventoryItemGearScoreTooltipBuilder
namespace Assets.Core.Game.Battle.Gui.Tooltips.Factory
{
    public class InventoryItemGearScoreTooltipBuilder
    {
        // PORTED_RVA: 0x4c8dd3c
        public string Build(global::Models.Model.InventoryItem.IInventoryItemDescription item)
        {
            if (!item.HasDurability)
            {
                return string.Empty;
            }

            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation("sync_ui_gear_score_caption_tip");
            global::System.Text.StringBuilder builder = new global::System.Text.StringBuilder();
            builder.Append(caption);
            builder.Append(": ");
            builder.AppendLine(item.GearScore.ToString());
            return builder.ToString();
        }

        // PORTED_RVA: 0x4c8df6c
        public InventoryItemGearScoreTooltipBuilder()
        {
        }
    }
}

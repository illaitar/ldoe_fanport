// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.JanitorDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class JanitorDialogViewDescription
    {
        public string AvailableRequirementId
        {
            // PORTED_RVA: 0x501bc1c
            get;
        }
        public string EndTsAmountId
        {
            // PORTED_RVA: 0x501bc24
            get;
        }
        public string ConfirmPurchaseContentViewId
        {
            // PORTED_RVA: 0x501bc2c
            get;
        }
        public string TraderName
        {
            // PORTED_RVA: 0x501bc34
            get;
            // PORTED_RVA: 0x501bc3c
            set;
        }
        public string TitleIcon
        {
            // PORTED_RVA: 0x501bc44
            get;
        }

        // PORTED_RVA: 0x501bc4c
        public JanitorDialogViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            AvailableRequirementId = global::Extensions.RawNodeExtension.GetString(descrNode, "available_requirement", "");
            EndTsAmountId = global::Extensions.RawNodeExtension.GetString(descrNode, "end_ts_amount", "");
            ConfirmPurchaseContentViewId = global::Extensions.RawNodeExtension.GetString(descrNode, "confirm_purchase_content_view_id", "");
            TraderName = global::Extensions.RawNodeExtension.GetString(descrNode, "trader_name", "");
            TitleIcon = global::Extensions.RawNodeExtension.GetString(descrNode, "title_icon", "");
        }
    }
}

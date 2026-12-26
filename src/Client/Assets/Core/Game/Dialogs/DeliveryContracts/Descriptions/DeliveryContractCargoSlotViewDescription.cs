// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractCargoSlotViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions
{
    public class DeliveryContractCargoSlotViewDescription
    {
        public int Index { get; }
        public string AvailabilityRequirementId { get; }
        public string UnavailabilityText { get; }
        public string UnavailabilityTextQuantity { get; }
        public bool BoxIsBuyable { get; }
        public string BuyBoxPriceActionId { get; }
        public string ConfirmPaymentDialogContentViewId { get; }

        // PORTED_RVA: 0x5208c18
        public DeliveryContractCargoSlotViewDescription(int index, IDictionary<string, object> node)
        {
            Index = index;
            AvailabilityRequirementId = node.GetString("availability_requirement_id", "");
            UnavailabilityText = node.GetString("unavailability_text", "");
            UnavailabilityTextQuantity = node.GetString("unavailability_text_quantity", "");
            BoxIsBuyable = node.GetBool("box_is_buyable", false);
            BuyBoxPriceActionId = node.GetString("buy_box_price_action_id", "");
            ConfirmPaymentDialogContentViewId = node.GetString("confirm_payment_dialog_content_view_id", "");
        }
    }
}

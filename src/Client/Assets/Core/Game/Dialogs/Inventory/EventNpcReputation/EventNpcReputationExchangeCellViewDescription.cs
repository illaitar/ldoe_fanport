// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventNpcReputationExchangeCellViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventNpcReputationExchangeCellViewDescription
    {
        // PORTED_RVA: 0x50df2f8
        public string StackId { get; }
        // PORTED_RVA: 0x50df300
        public string LimitId { get; }
        // PORTED_RVA: 0x50df308
        public bool IsBuyable { get; }
        // PORTED_RVA: 0x50df310
        public bool IsDropable { get; }
        // PORTED_RVA: 0x50df318
        public string AvailabilityRequirementId { get; }
        // PORTED_RVA: 0x50df320
        public string ConfirmPaymentDialogContentViewId { get; }
        // PORTED_RVA: 0x50df328
        public string BuyPriceActionId { get; }

        // PORTED_RVA: 0x50df330
        public EventNpcReputationExchangeCellViewDescription(IDictionary<string, object> descrNode)
        {
            StackId = descrNode.GetString("stack_id");
            LimitId = descrNode.GetString("limit_id");
            IsBuyable = descrNode.GetBool("is_buyable");
            IsDropable = descrNode.GetBool("is_dropable");
            AvailabilityRequirementId = descrNode.GetString("availability_requirement_id", "true_requirement");
            ConfirmPaymentDialogContentViewId = descrNode.GetString("confirm_payment_dialog_content_view_id");
            BuyPriceActionId = descrNode.GetString("buy_price_action_id");
        }
    }
}

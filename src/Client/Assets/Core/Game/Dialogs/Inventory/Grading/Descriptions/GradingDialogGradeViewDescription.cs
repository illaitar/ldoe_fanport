// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Grading.Descriptions.GradingDialogGradeViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Grading.Descriptions
{
    public class GradingDialogGradeViewDescription
    {
        // PORTED_RVA: 0x50cd39c
        public string GradeActionId { get; }

        // PORTED_RVA: 0x50cd3a4
        public string PriceAmountId { get; }

        // PORTED_RVA: 0x50cd3ac
        public GradingDialogGradeViewDescription(IDictionary<string, object> node)
        {
            GradeActionId = node.GetString("action_id", string.Empty);
            PriceAmountId = node.GetString("price_amount_id", string.Empty);
        }
    }
}

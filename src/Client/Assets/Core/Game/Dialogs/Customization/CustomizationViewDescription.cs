// PORTED_CLASS: Assets.Core.Game.Dialogs.Customization.CustomizationViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Customization
{
    public class CustomizationViewDescription
    {
        // PORTED_RVA: 0x52101d8
        // PORTED_RVA: 0x52101e0
        public string PriceId { get; private set; }

        // PORTED_RVA: 0x52101e8
        // PORTED_RVA: 0x52101f0
        public string PriceAmountId { get; private set; }

        // PORTED_RVA: 0x52101f8
        // PORTED_RVA: 0x5210200
        public string FreeRequirementId { get; private set; }

        // PORTED_RVA: 0x5210208
        // PORTED_RVA: 0x5210210
        public string StatGender { get; private set; }

        // PORTED_RVA: 0x5210218
        // PORTED_RVA: 0x5210220
        public string ConfirmDialogContentId { get; set; }

        // PORTED_RVA: 0x5210228
        // PORTED_RVA: 0x5210230
        public Dictionary<string, CustomizationStatViewDescription> Stats { get; private set; }

        // PORTED_RVA: 0x5210238
        public CustomizationViewDescription(IDictionary<string, object> descrNode)
        {
            PriceId = descrNode.GetString("price_id", string.Empty);
            PriceAmountId = descrNode.GetString("price_amount_id", string.Empty);
            FreeRequirementId = descrNode.GetString("free_requirement_id", string.Empty);
            ConfirmDialogContentId = descrNode.GetString("confirm_dialog_content_id", string.Empty);
            StatGender = descrNode.GetString("stat_gender", string.Empty);

            IDictionary<string, object> statsNode = descrNode.GetNode("stats");
            Stats = new Dictionary<string, CustomizationStatViewDescription>();
            foreach (string key in statsNode.Keys)
            {
                Stats.Add(key, new CustomizationStatViewDescription(statsNode.GetNode(key)));
            }
        }
    }
}

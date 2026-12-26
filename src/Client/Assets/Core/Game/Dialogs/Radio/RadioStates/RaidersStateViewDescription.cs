// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RaidersStateViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class RaidersStateViewDescription
    {
        // PORTED_RVA: 0x4ed64fc
        // PORTED_RVA: 0x4ed6504
        public string YesNoCaptionText { get; private set; }

        // PORTED_RVA: 0x4ed650c
        // PORTED_RVA: 0x4ed6514
        public string YesNoDescriptionText { get; private set; }

        // PORTED_RVA: 0x4ed651c
        // PORTED_RVA: 0x4ed6524
        public string YesNoConfirmText { get; private set; }

        // PORTED_RVA: 0x4ed652c
        // PORTED_RVA: 0x4ed6534
        public string RequirementId { get; private set; }

        // PORTED_RVA: 0x4ed6020
        public RaidersStateViewDescription(IDictionary<string, object> descrNode)
        {
            YesNoCaptionText = descrNode.GetString("yes_no_caption_text", string.Empty);
            YesNoDescriptionText = descrNode.GetString("yes_no_description_text", string.Empty);
            YesNoConfirmText = descrNode.GetString("yes_no_confirm_text", string.Empty);
            RequirementId = descrNode.GetString("requirement_id", string.Empty);
        }
    }
}

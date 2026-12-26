// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests.RaidersEventQuestViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests
{
    public class RaidersEventQuestViewDescription
    {
        public string Message1
        {
            // PORTED_RVA: 0x4f71498
            get;
            // PORTED_RVA: 0x4f714a0
            private set;
        }

        public string Message2
        {
            // PORTED_RVA: 0x4f714a8
            get;
            // PORTED_RVA: 0x4f714b0
            private set;
        }

        public string SkipPriceActionId
        {
            // PORTED_RVA: 0x4f714b8
            get;
            // PORTED_RVA: 0x4f714c0
            private set;
        }

        public string RequirementId
        {
            // PORTED_RVA: 0x4f714c8
            get;
            // PORTED_RVA: 0x4f714d0
            private set;
        }

        public string ResourceId
        {
            // PORTED_RVA: 0x4f714d8
            get;
            // PORTED_RVA: 0x4f714e0
            private set;
        }

        public string StackId
        {
            // PORTED_RVA: 0x4f714e8
            get;
            // PORTED_RVA: 0x4f714f0
            private set;
        }

        public string Image
        {
            // PORTED_RVA: 0x4f714f8
            get;
            // PORTED_RVA: 0x4f71500
            private set;
        }

        public string SkipPriceAmountId
        {
            // PORTED_RVA: 0x4f71508
            get;
            // PORTED_RVA: 0x4f71510
            private set;
        }

        // PORTED_RVA: 0x4f71518
        public RaidersEventQuestViewDescription(IDictionary<string, object> descrNode)
        {
            Message1 = descrNode.GetString("message_1", string.Empty);
            Message2 = descrNode.GetString("message_2", string.Empty);
            SkipPriceAmountId = descrNode.GetString("skip_price_amount_id", string.Empty);
            SkipPriceActionId = descrNode.GetString("skip_price_action_id", string.Empty);
            RequirementId = descrNode.GetString("requirement_id", string.Empty);
            ResourceId = descrNode.GetString("resource_id", string.Empty);
            StackId = descrNode.GetString("stack_id", string.Empty);
            Image = descrNode.GetString("image", string.Empty);
        }
    }
}

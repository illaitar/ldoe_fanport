// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests.RaidersEventQuestWindowViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids.Quests
{
    public class RaidersEventQuestWindowViewDescription
    {
        public string ActionId
        {
            // PORTED_RVA: 0x4f71744
            get;
            // PORTED_RVA: 0x4f7174c
            private set;
        }

        public string RejectActionId
        {
            // PORTED_RVA: 0x4f71754
            get;
            // PORTED_RVA: 0x4f7175c
            private set;
        }

        public string ReputationResourceId
        {
            // PORTED_RVA: 0x4f71764
            get;
            // PORTED_RVA: 0x4f7176c
            private set;
        }

        public string WelcomeMessage
        {
            // PORTED_RVA: 0x4f71774
            get;
            // PORTED_RVA: 0x4f7177c
            private set;
        }

        public string CompleteWessage
        {
            // PORTED_RVA: 0x4f71784
            get;
            // PORTED_RVA: 0x4f7178c
            private set;
        }

        public string WelcomeNotification
        {
            // PORTED_RVA: 0x4f71794
            get;
            // PORTED_RVA: 0x4f7179c
            private set;
        }

        public string CompleteNotification
        {
            // PORTED_RVA: 0x4f717a4
            get;
            // PORTED_RVA: 0x4f717ac
            private set;
        }

        public string RejectDialogCaption
        {
            // PORTED_RVA: 0x4f717b4
            get;
            // PORTED_RVA: 0x4f717bc
            private set;
        }

        public string RejectDialogDescription
        {
            // PORTED_RVA: 0x4f717c4
            get;
            // PORTED_RVA: 0x4f717cc
            private set;
        }

        public string RejectDialogConfirm
        {
            // PORTED_RVA: 0x4f717d4
            get;
            // PORTED_RVA: 0x4f717dc
            private set;
        }

        public string ConfirmPaymentDialogContentViewId
        {
            // PORTED_RVA: 0x4f717e4
            get;
        }

        public Dictionary<string, RaidersEventQuestViewDescription> Quests
        {
            // PORTED_RVA: 0x4f717ec
            get;
            // PORTED_RVA: 0x4f717f4
            private set;
        }

        // PORTED_RVA: 0x4f717fc
        public RaidersEventQuestWindowViewDescription(IDictionary<string, object> descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            RejectActionId = descrNode.GetString("reject_action_id", string.Empty);
            ReputationResourceId = descrNode.GetString("reputation_resource_id", string.Empty);
            WelcomeMessage = descrNode.GetString("welcome_message", string.Empty);
            CompleteWessage = descrNode.GetString("complete_phrase", string.Empty);
            WelcomeNotification = descrNode.GetString("welcome_notification", string.Empty);
            CompleteNotification = descrNode.GetString("complete_notification", string.Empty);
            RejectDialogCaption = descrNode.GetString("reject_dialog_caption", string.Empty);
            RejectDialogDescription = descrNode.GetString("reject_dialog_description", string.Empty);
            RejectDialogConfirm = descrNode.GetString("reject_dialog_confirm", string.Empty);
            ConfirmPaymentDialogContentViewId = descrNode.GetString("confirm_payment_dialog_content_view_id", string.Empty);
            Quests = new Dictionary<string, RaidersEventQuestViewDescription>();
            IDictionary<string, object> questsNode = descrNode.GetNode("quests");
            foreach (KeyValuePair<string, object> kvp in questsNode)
            {
                Quests.Add(kvp.Key, new RaidersEventQuestViewDescription(questsNode.GetNode(kvp.Key)));
            }
        }
    }
}

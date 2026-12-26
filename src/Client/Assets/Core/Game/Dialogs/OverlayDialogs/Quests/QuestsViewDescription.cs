// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.QuestsViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class QuestsViewDescription
    {
        // PORTED_RVA: 0x4f76fd4
        // PORTED_RVA: 0x4f76fdc
        public string ActionId { get; private set; }

        // PORTED_RVA: 0x4f76fe4
        // PORTED_RVA: 0x4f76fec
        public string ShowActionId { get; private set; }

        // PORTED_RVA: 0x4f76ff4
        // PORTED_RVA: 0x4f76ffc
        public string WelcomeMessage { get; private set; }

        // PORTED_RVA: 0x4f77004
        // PORTED_RVA: 0x4f7700c
        public string CompleteWessage { get; private set; }

        // PORTED_RVA: 0x4f77014
        // PORTED_RVA: 0x4f7701c
        public string PersonImage { get; private set; }

        // PORTED_RVA: 0x4f77024
        // PORTED_RVA: 0x4f7702c
        public string DialogCaption { get; private set; }

        // PORTED_RVA: 0x4f77034
        // PORTED_RVA: 0x4f7703c
        public Dictionary<string, QuestViewDescription> Quests { get; private set; }

        // PORTED_RVA: 0x4f765b8
        public QuestsViewDescription(IDictionary<string, object> descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            ShowActionId = descrNode.GetString("show_action_id", string.Empty);
            WelcomeMessage = descrNode.GetString("welcome_message", string.Empty);
            CompleteWessage = descrNode.GetString("complete_phrase", string.Empty);
            PersonImage = descrNode.GetString("person_image", string.Empty);
            DialogCaption = descrNode.GetString("dialog_caption", string.Empty);
            IDictionary<string, object> questsNode = descrNode.GetNode("quests");
            Quests = new Dictionary<string, QuestViewDescription>();
            foreach (KeyValuePair<string, object> kvp in questsNode)
            {
                Quests[kvp.Key] = new QuestViewDescription(questsNode.GetNode(kvp.Key));
            }
        }
    }
}

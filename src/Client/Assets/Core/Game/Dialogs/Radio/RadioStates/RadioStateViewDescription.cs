// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RadioStateViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class RadioStateViewDescription
    {
        public const string DefaultQuestButtonPrefab = "prefab_RadioDialogQuest";

        // PORTED_RVA: 0x4ed5e00
        public List<float> BarPositions { get; }

        // PORTED_RVA: 0x4ed5e08
        public string Type { get; }

        // PORTED_RVA: 0x4ed5e10
        public string ContentViewId { get; }

        // PORTED_RVA: 0x4ed5e18
        public string ActionId { get; }

        // PORTED_RVA: 0x4ed5e20
        public string QuestButtonCaption { get; }

        // PORTED_RVA: 0x4ed5e28
        public string QuestButtonPrefab { get; }

        // PORTED_RVA: 0x4ed5e30
        public string QuestButtonDescription { get; }

        // PORTED_RVA: 0x4ed5e38
        public string QuestButtonTimerAmountId { get; }

        // PORTED_RVA: 0x4ed5e40
        public string ButtonShowRequirementId { get; }

        // PORTED_RVA: 0x4ed5e48
        public string TraderName { get; }

        // PORTED_RVA: 0x4ed5e50
        public List<RadioStateMessageViewDescription> Messages { get; }

        // PORTED_RVA: 0x4ecf948
        public RadioStateViewDescription(IDictionary<string, object> descrNode)
        {
            BarPositions = descrNode.GetFloatList("bar_positions");
            Type = descrNode.GetString("type", string.Empty);
            ContentViewId = descrNode.GetString("content_view_id", string.Empty);
            ActionId = descrNode.GetString("action_id", string.Empty);
            QuestButtonCaption = descrNode.GetString("quest_button_caption", string.Empty);
            QuestButtonPrefab = descrNode.GetString("quest_button_prefab", DefaultQuestButtonPrefab);
            QuestButtonDescription = descrNode.GetString("quest_button_description", string.Empty);
            QuestButtonTimerAmountId = descrNode.GetString("quest_button_timer_amount_id", string.Empty);
            ButtonShowRequirementId = descrNode.GetString("button_show_requirement_id", string.Empty);
            TraderName = descrNode.GetString("trader_name", string.Empty);
            Messages = new List<RadioStateMessageViewDescription>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("messages"))
            {
                Messages.Add(new RadioStateMessageViewDescription(node));
            }
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial
{
    public class TutorialDescription
    {
        private global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.NotificationDescription> _notification = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.NotificationDescription>();

        // PORTED_RVA: 0x4bd66f8
        // PORTED_RVA: 0x4bd6700
        public string ResourceId { get; private set; }

        // PORTED_RVA: 0x4bd6708
        // PORTED_RVA: 0x4bd6710
        public string ForestExperienceFlag { get; private set; }

        // PORTED_RVA: 0x4bd6718
        // PORTED_RVA: 0x4bd6720
        public string LocationExitTerm { get; private set; }

        // PORTED_RVA: 0x4bd6728
        // PORTED_RVA: 0x4bd6730
        public int EndAmount { get; private set; }

        // PORTED_RVA: 0x4bd6738
        // PORTED_RVA: 0x4bd6740
        public int ForestExperienceAmount { get; private set; }

        // PORTED_RVA: 0x4bd6748
        // PORTED_RVA: 0x4bd6750
        public global::System.Collections.Generic.IDictionary<string, object> TutorSpeech { get; private set; }

        // PORTED_RVA: 0x4bd6758
        // PORTED_RVA: 0x4bd6760
        public global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<string>> ObjectIds { get; private set; }

        // PORTED_RVA: 0x4bd6768
        // PORTED_RVA: 0x4bd6770
        public global::System.Collections.Generic.List<string> TutorFlagIds { get; private set; }

        // PORTED_RVA: 0x4bd6778
        // PORTED_RVA: 0x4bd6780
        public global::System.Collections.Generic.List<string> StepText { get; private set; }

        // PORTED_RVA: 0x4bd6788
        // PORTED_RVA: 0x4bd6790
        public global::System.Collections.Generic.HashSet<int> ExitSteps { get; private set; }

        // PORTED_RVA: 0x4bd6798
        // PORTED_RVA: 0x4bd67a0
        public global::System.Collections.Generic.HashSet<int> ArrowSteps { get; private set; }

        // PORTED_RVA: 0x4bd67a8
        // PORTED_RVA: 0x4bd67b0
        public bool IsUiArrow { get; private set; }

        // PORTED_RVA: 0x4bd67b8
        public TutorialDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            ResourceId = node.GetString("tutorial_resource_id", string.Empty);
            EndAmount = node.GetInt("end_amount", 0);
            StepText = node.GetStringList("steps_text");
            TutorFlagIds = node.GetStringList("flags");
            ObjectIds = node.GetListHashSetString("object_ids");
            ExitSteps = new global::System.Collections.Generic.HashSet<int>(node.GetIntList("exit_steps"));
            ArrowSteps = new global::System.Collections.Generic.HashSet<int>(node.GetIntList("arrow_steps"));
            global::System.Collections.Generic.IDictionary<string, object> notificationNode = node.GetNode("notification");
            foreach (string key in notificationNode.Keys)
            {
                _notification[key] = new global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.NotificationDescription(notificationNode.GetNode(key));
            }

            ForestExperienceFlag = node.GetString("forest_experience_flag", string.Empty);
            LocationExitTerm = node.GetString("location_exit_term", string.Empty);
            ForestExperienceAmount = node.GetInt("forest_experience_amount", 0);
            TutorSpeech = RawNodeDetacher.DetachRawNode(node.GetNode("speech"));
            IsUiArrow = node.GetBool("is_ui_arrow", false);
        }

        // PORTED_RVA: 0x4bd6ed8
        public global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.NotificationDescription GetDescription(string objectId)
        {
            return _notification[objectId];
        }
    }
}

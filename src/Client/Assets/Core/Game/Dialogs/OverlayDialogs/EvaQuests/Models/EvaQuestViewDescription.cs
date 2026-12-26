// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.Models.EvaQuestViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.Models
{
    public class EvaQuestViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f96234
        public global::System.Collections.Generic.List<string> RewardIconIds { get; }
        // PORTED_RVA: 0x4f9623c
        public global::System.Collections.Generic.List<int> BattlePassPoints { get; }
        // PORTED_RVA: 0x4f96244
        public string QuestIconId { get; }
        // PORTED_RVA: 0x4f9624c
        public string LocalizeDescription { get; }
        // PORTED_RVA: 0x4f96254
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement ShowRequirement { get; }

        // PORTED_RVA: 0x4f9625c
        public EvaQuestViewDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            QuestIconId = global::Extensions.RawNodeExtension.GetString(descrNode, "quest_picture_id", string.Empty);
            RewardIconIds = global::Extensions.RawNodeExtension.GetStringList(descrNode, "reward_picture_ids");
            LocalizeDescription = global::Extensions.RawNodeExtension.GetString(descrNode, "localize_description", string.Empty);
            BattlePassPoints = global::Extensions.RawNodeExtension.GetIntList(descrNode, "battle_path_points");
            ShowRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "show_requirement"));
        }
    }
}

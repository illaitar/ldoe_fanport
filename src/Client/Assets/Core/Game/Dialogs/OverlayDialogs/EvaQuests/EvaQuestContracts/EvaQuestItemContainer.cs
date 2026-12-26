// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts
{
    public sealed class EvaQuestItemContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.UI.State.StateGroup QuestState;
        public global::Assets.Core.Game.UI.State.StateGroup DifficultyStateGroup;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image QuestIcon;
        public global::System.Collections.Generic.List<global::UnityEngine.UI.Image> RewardIcons;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::TMPro.CustomText> BpRewards;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button SelectButton;

        // PORTED_RVA: 0x4f96c04
        public EvaQuestItemContainer()
        {
        }
    }
}

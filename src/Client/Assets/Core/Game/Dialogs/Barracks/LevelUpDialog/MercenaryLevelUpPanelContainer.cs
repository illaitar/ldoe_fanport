// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLevelUpPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog
{
    public class MercenaryLevelUpPanelContainer : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryGradeUpController GradeUpController;
        public global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLevelUpController LevelUpController;
        public global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.StatsState.MercenaryStatsLevelUpController StatsController;
        public global::UnityEngine.UI.Button BuyButton;
        public global::Assets.Core.Game.Dialogs.Barracks.GradeUpExperienceController MercenaryExpController;
        public global::Assets.Core.Game.UI.State.StateGroup StateGroup;
        public global::UnityEngine.UI.Button CloseButton;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _header;

        // PORTED_RVA: 0x52c331c
        public void SetHeader(string text)
        {
            _header.text = text;
        }

        public MercenaryLevelUpPanelContainer() { }
    }
}

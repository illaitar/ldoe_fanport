// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.BarracksDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class BarracksDialogContainer : global::UnityEngine.MonoBehaviour
    {
        public global::I2.Loc.Localize DialogTitleLabel;
        public global::UnityEngine.UI.Image DialogTitleIcon;
        public global::TMPro.CustomText BuildingLevelLabel;
        public global::UnityEngine.UI.Button CloseButton;
        public global::UnityEngine.GameObject Root;
        public global::TMPro.CustomText CurrentMercenaryNameLabel;
        public global::TMPro.CustomText MessageTextLabel;
        public global::Assets.Core.Game.UI.State.StateGroup RarityState;
        public global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenariesListPanelController BarracksMercenariesListPanelController;
        public global::Assets.Core.Game.Dialogs.Barracks.MercenaryFullStatController MercenaryFullStatController;
        public global::Assets.Core.Game.UI.State.StateGroup MercenaryFullStatsStateGroup;
        public global::Assets.Core.Game.UI.State.StateGroup MercenaryInfoState;
        public global::Assets.Core.Game.Dialogs.Barracks.MercenaryGearScoreController MercenaryGearScoreController;
        public global::UnityEngine.UI.Button FullStatButton;
        public global::UnityEngine.UI.Button FullStatCloseButton;
        public global::Assets.Core.Game.Dialogs.Barracks.MercenaryShortStatController MercenaryShortStatController;
        public global::Assets.Core.Game.Dialogs.Barracks.ExperienceController MercenaryExpController;
        public global::Assets.Core.Game.Dialogs.Barracks.MercenaryFractionController MercenaryFractionController;
        public global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRoleController MercenaryRoleController;
        public global::UnityEngine.Transform CharacterPlacer;
        public global::Assets.Core.UI.Common.RawImageModel.RawImageModelContainer ModelRenderer;
        public global::UnityEngine.UI.Button HireButton;
        public global::UnityEngine.UI.Button UpgradeButton;
        public global::Assets.Core.Game.UI.State.StateGroup UpgradeButtonState;
        public global::Assets.Core.Game.UI.State.StateGameObject ActiveButtonsState;
        public global::Assets.Core.Game.UI.State.StateGroup MessageLabelState;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.NewMercenaryPerkController> Perks;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryResourceViewContainer _resourceViewContainer;

        public global::Assets.Core.Game.Dialogs.Barracks.MercenaryResourceViewContainer ResourceViewContainer
        {
            // PORTED_RVA: 0x52ba63c
            get => _resourceViewContainer;
        }

        public BarracksDialogContainer() { }
    }
}

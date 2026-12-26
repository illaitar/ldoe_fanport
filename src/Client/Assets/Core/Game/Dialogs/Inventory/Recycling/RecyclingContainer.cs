// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingContainer
namespace Assets.Core.Game.Dialogs.Inventory.Recycling
{
    public class RecyclingContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        public global::UnityEngine.GameObject TipLabelGo;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.CanvasGroup ProcessGroup;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText TimeLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::TMPro.CustomText> ChanceLabels;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button SkipButton;
        public global::UnityEngine.GameObject SkipButtonGo;
        public global::TMPro.CustomText SkipAmountLabel;
        public global::Assets.Core.Game.UI.State.StateGameObject PriceEnabledState;
        public global::Assets.Core.Game.Dialogs.AdsButtonContainer AdsButtonContainer;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.TweenAnimation WorkAnimation;
        public global::UnityEngine.Animation LinesAnimation;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingAnimatedLines> AnimatedLines;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController InputInventory;
        public global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController OutputInventory;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingResultInfoController> RecyclingResultInfo;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button ListButton;
        public global::UnityEngine.GameObject ListButtonGo;
        public global::Assets.Core.Game.Dialogs.Inventory.Recycling.AnimatedRecyclingItemExperienceBar ItemExperienceBar;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingTypesController RecyclingTypes;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.ButtonContainer GradeButton;
        [global::UnityEngine.SpaceAttribute]
        public global::I2.Loc.Localize Tip;
        public global::I2.Loc.Localize Title;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Craft.Controllers.LabelNotifyController _failNotification;

        // PORTED_RVA: 0x50a6494
        public void ShowFailNotification(string label)
        {
            if (_failNotification != null)
            {
                _failNotification.Show(label);
            }
        }

        // PORTED_RVA: 0x50a652c
        public RecyclingContainer()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.AcidBathDialogContainer
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class AcidBathDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public RectTransform Transform;
        public Image TitleIcon;
        [SpaceAttribute]
        public CustomText TitleLabel;
        [SpaceAttribute]
        public GameObject PlaceDragItemHerePanelGo;
        public GameObject CleaningInProgressPanelGo;
        public CustomText ProgressTimerLabel;
        [SpaceAttribute]
        public Button SkipButton;
        public GameObject SkipButtonGo;
        public CustomText SkipAmountLabel;
        public StateGameObject PriceEnabledState;
        public AdsButtonContainer AdsButtonContainer;
        [SpaceAttribute]
        public GameObject ProgressBarGo;
        public Image FilterProgressBar;
        [SpaceAttribute]
        public WorkbenchStackDropController FilterSlot;
        public WorkbenchStackDropController AcidSlot;
        public WorkbenchDragBoxController BoxSlot;
        [SpaceAttribute]
        [SerializeField]
        private LabelNotifyController _failNotification;

        // PORTED_RVA: 0x51438a4
        public void ShowFailNotification(string label)
        {
            if (_failNotification != null)
            {
                _failNotification.Show(label);
            }
        }

        // PORTED_RVA: 0x514393c
        public AcidBathDialogContainer()
        {
        }
    }
}

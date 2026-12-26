// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDialogContainer
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDialogContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        public GameObject ResultGo;
        public GameObject ResultPreviewGo;
        public GameObject SkipButtonGo;
        public GameObject StartButtonGo;
        public GameObject ConsumeButtonGo;
        public GameObject TrashButtonGo;
        public GameObject CookingTimeGo;
        public GameObject Saucepan;
        [SpaceAttribute]
        public CanvasGroup LockGroup;
        public StateGameObject PriceEnabledState;
        [SpaceAttribute]
        public Image ResultIcon;
        [SpaceAttribute]
        public CustomText SkipAmount;
        public CustomText CookingTime;
        public Image TimerImage;
        public CustomText FoodDescription;
        public GameObject FoodDescriptionGo;
        public CustomText ResultName;
        [SpaceAttribute]
        public Button SkipButton;
        public Button StartButton;
        public Button ConsumeButton;
        public Button RecipesButton;
        public Button TrashButton;
        public AdsButtonContainer AdsButtonContainer;
        [SpaceAttribute]
        public InventoryCellController ResultCell;
        public InventoryCellController[] InputCells;
        public Animator SaucepanAnimator;
        [SpaceAttribute]
        public GameObject NotificationGo;
        public CustomText NotificationLabel;
        public AlphaAnimation NotificationAnimation;
        [SpaceAttribute]
        public string NotEnoughInventorySpaceTerm;

        // PORTED_RVA: 0x50f7400
        public CookingDialogContainer()
        {
        }
    }
}

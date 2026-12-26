// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderUiContainer
using Assets.Core.Any.Tween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class BuilderUiContainer : MonoBehaviour
    {
        public GameObject RootGo;

        [Space]
        public Button CloseButton;

        [Space]
        public RectTransform TabsContainer;
        public BuilderItemsPresenter BuilderItemsPresenter;

        [Space]
        public RoofButtonController RoofButtonController;
        public InfoPanelController InfoPanelController;

        [Space]
        public AlphaAnimation NotifyAnimation;
        public GameObject NotifyGo;
        public CustomText Notify;

        [Space]
        public ShopButtonController ShopButtonController;

        // PORTED_RVA: 0x4ca6ef8
        public BuilderUiContainer()
        {
        }
    }
}

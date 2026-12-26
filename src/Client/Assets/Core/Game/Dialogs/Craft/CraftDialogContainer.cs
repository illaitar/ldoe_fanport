// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.CraftDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;
using Assets.Core.Game.Dialogs.Craft.Controllers;

namespace Assets.Core.Game.Dialogs.Craft
{
    public class CraftDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button CloseButton;
        [Space]
        public DescriptionPanelController DescriptionPanelController;
        [Space]
        public CanvasGroup ContentGroup;
        public CanvasGroup HeaderGroup;
        public GameObject CraftProgressBarGo;
        public Transform CraftProgressBarTransform;
        public Image CraftBarImage;
        [Space]
        public LabelNotifyController LabelNotifyController;
        public ResearchItemsPanelController ResearchItemsPanelController;
        public RecipeCategoryFilterController RecipeCategoryFilterController;

        // PORTED_RVA: 0x52177f8
        public CraftDialogContainer()
        {
        }
    }
}

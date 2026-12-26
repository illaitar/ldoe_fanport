// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.Containers.Packs;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class TutorialDialogContainer : MonoBehaviour
    {
        public StateGroup CloseButtonsInteractableState;
        public CustomText InteractableDelayTimerAmount;
        public CustomText HeaderCaption;
        public Button LeftButton;
        public Button RightButton;
        public List<ShopPackBannerPointContainer> PointContainers;
        public Transform PointRoot;
        public ThreePictureTutorialSubDialogView ThreePictureTutorialSubDialogView;
        public RewardsSetTutorialSubDialogView RewardsSetTutorialSubDialogView;
        public PossibleItemsTutorialSubDialogView PossibleItemsTutorialSubDialogView;

        // PORTED_RVA: 0x4f1c86c
        public TutorialDialogContainer()
        {
        }
    }
}

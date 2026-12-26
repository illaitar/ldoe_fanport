// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintingBottomPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintingBottomPanelContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public GameObject PaintButtonGo;
        public GameObject ChooseButtonGo;
        public StateGroup ChooseButtonStateGroup;
        [Space]
        public Button PaintButton;
        public Button ChooseButton;
        [Space]
        public PaintingPricesPanelController PricesPanelController;

        // PORTED_RVA: 0x5273710
        public PaintingBottomPanelContainer()
        {
        }
    }
}

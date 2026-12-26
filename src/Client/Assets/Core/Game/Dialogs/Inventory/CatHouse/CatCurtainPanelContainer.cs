// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatCurtainPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatCurtainPanelContainer : MonoBehaviour
    {
        public GameObject Root;
        [Space]
        public CustomText Label;
        public CustomText ItemsAmount;
        public StateImage StateImage;
        [Space]
        public Transform ItemsRoot;
        [Space]
        public Button CloseCurtainButton;
        public Button AddCatButton;
        public Localize AddCatButtonLabel;
        [Space]
        public StateElementBase PositionState;
        public StateElementBase ButtonState;
        public StateElementBase InfoState;
        [Space]
        public ScrollRect CatsListScroll;

        // PORTED_RVA: 0x5167e6c
        public CatCurtainPanelContainer()
        {
        }
    }
}

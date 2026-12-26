// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintSelectionItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintSelectionItemContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public GameObject Locked;
        public GameObject FreeStatus;
        public GameObject RareObject;
        public GameObject SelectionObject;
        public GameObject InactivePressedObject;
        public GameObject SelectedIconObject;
        [Space]
        public CanvasGroup CanvasGroup;
        [Space]
        public CustomText Name;
        public StateGroup RareState;
        [Space]
        public Image Icon;
        [Space]
        public float LockedAlpha = 0.4f;

        // PORTED_RVA: 0x5272944
        public PaintSelectionItemContainer()
        {
        }
    }
}

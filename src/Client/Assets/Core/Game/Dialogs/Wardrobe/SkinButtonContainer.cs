// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.SkinButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class SkinButtonContainer : MonoBehaviour
    {
        public Button Button;
        public Image Notification;
        public GameObject Selection;
        public Image SelectionBackground;
        public Image Lock;
        public StateGraphicColor RareState;
        public Image Icon;
        public Image Selected;
        [Space]
        [Range(0f, 1f)]
        public float ActiveColorAlpha;
        [Range(0f, 1f)]
        public float InactiveColorAlpha;

        // PORTED_RVA: 0x4f087fc
        public SkinButtonContainer()
        {
        }
    }
}

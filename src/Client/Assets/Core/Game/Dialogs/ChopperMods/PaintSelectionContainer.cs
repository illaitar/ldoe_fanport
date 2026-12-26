// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintSelectionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintSelectionContainer : MonoBehaviour
    {
        public GameObject Root;
        public GameObject NoPatternsNotifyGo;
        public ScrollRect ContentScrollRect;
        public RectTransform SectionsContent;
        public InfinityPaintSelectionScrollView InfinityScroll;

        // PORTED_RVA: 0x5271844
        public PaintSelectionContainer()
        {
        }
    }
}

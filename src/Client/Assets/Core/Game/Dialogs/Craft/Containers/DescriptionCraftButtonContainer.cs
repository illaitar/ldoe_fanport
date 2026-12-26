// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.DescriptionCraftButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Assets.Core.Game.Battle.InputModule;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class DescriptionCraftButtonContainer : MonoBehaviour
    {
        [Space]
        public GameObject RootGo;
        public RectTransform RootTransform;
        [Space]
        public CustomText ButtonLabel;
        [Space]
        public Button Button;
        public Image ButtonImage;
        [Space]
        public SingleShortcutTip ShortcutTip;

        // PORTED_RVA: 0x5221744
        public DescriptionCraftButtonContainer()
        {
        }
    }
}

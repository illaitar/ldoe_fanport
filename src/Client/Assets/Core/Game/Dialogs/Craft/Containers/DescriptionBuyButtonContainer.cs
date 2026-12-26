// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.DescriptionBuyButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;
using Assets.Core.Game.Battle.InputModule;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class DescriptionBuyButtonContainer : MonoBehaviour
    {
        [Space]
        public GameObject RootGo;
        [Space]
        public Button Button;
        [Space]
        public SingleShortcutTip ShortcutTip;

        // PORTED_RVA: 0x522173c
        public DescriptionBuyButtonContainer()
        {
        }
    }
}

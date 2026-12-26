// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StacksToResource.StacksConversionItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.StacksToResource
{
    public class StacksConversionItemContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public RectTransform RootTransform;
        [Space]
        public Image Icon;
        [Space]
        public CustomText Count;

        // PORTED_RVA: 0x50990bc
        public StacksConversionItemContainer()
        {
        }
    }
}

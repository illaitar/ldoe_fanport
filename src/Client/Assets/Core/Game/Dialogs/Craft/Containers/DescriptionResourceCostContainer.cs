// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.DescriptionResourceCostContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class DescriptionResourceCostContainer : MonoBehaviour
    {
        public Image Image;
        public CustomText NeedAmountLabel;
        public int NeedAmountSize;
        public int CurrentAmountSize;
        public string CurrentAmountColor;
        public string NotEnoughAmountColor;

        // PORTED_RVA: 0x5221dd8
        public DescriptionResourceCostContainer()
        {
        }
    }
}

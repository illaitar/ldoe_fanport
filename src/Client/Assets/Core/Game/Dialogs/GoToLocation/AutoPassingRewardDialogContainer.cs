// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.AutoPassingRewardDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.Tween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public class AutoPassingRewardDialogContainer : MonoBehaviour
    {
        [Serializable]
        public struct CurrencyInfo
        {
            public GameObject Root;
            public Image Icon;
            public CustomText Label;
            public ScaleAnimation Animation;

            // PORTED_RVA: 0x5002568
            public bool IsActive => Root.activeSelf;

            // PORTED_RVA: 0x50013f4
            public void SetActive(bool active)
            {
                Root.SetActive(active);
            }
        }

        [Space]
        public CanvasGroup Group;

        [Space]
        public CustomText ExperienceLabel;
        public CurrencyInfo[] Currencies;

        [Space]
        public GameObject PriceGo;
        public GameObject EnergyIconGo;
        public GameObject OtherResourceIconGo;

        [Space]
        public CustomText PriceAmount;
        public CustomText SuppliesAmount;

        [Space]
        public Button PayButton;
        public CustomText PayButtonLabel;

        [Space]
        public ScaleAnimation ExperienceAnimation;

        [Space]
        public GameObject[] Rows;
        public AutoPassingRewardCellController[] Cells;

        // PORTED_RVA: 0x5001410
        public void SwitchOffResourcePanelFromIndex(int startIndex)
        {
            for (int i = startIndex; i < Currencies.Length; i++)
            {
                Currencies[i].SetActive(false);
            }
        }

        // PORTED_RVA: 0x5003150
        public AutoPassingRewardDialogContainer()
        {
        }
    }
}

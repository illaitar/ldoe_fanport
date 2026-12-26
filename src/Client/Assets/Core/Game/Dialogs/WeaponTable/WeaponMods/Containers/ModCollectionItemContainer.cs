// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers.ModCollectionItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Client.UI.Common.ClickHoldController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers
{
    public class ModCollectionItemContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public GameObject ButtonRoot;

        [Space]
        public RectTransform TipTransform;

        [Space]
        public Image Icon;

        [Space]
        public CustomText CollectionCount;
        public CustomText AvailableCount;

        [Space]
        public Button AddButton;
        public GuiClickController TooltipButton;

        private const string NotEnoughStr = "<color=#c83223>{0}</color>/{1}";
        private const string EnoughStr = "<color=#FFFFFF>{0}</color>/{1}";

        // PORTED_RVA: 0x4dc2bac
        public void SetCollectionCount(int count, int maxCount)
        {
            string format = count >= maxCount ? EnoughStr : NotEnoughStr;
            int clampedCount = count >= maxCount ? maxCount : count;
            CollectionCount.text = string.Format(format, clampedCount, maxCount);
        }

        // PORTED_RVA: 0x4dc6edc
        public ModCollectionItemContainer()
        {
        }
    }
}

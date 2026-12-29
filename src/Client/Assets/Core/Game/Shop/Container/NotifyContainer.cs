// PORTED_CLASS: Assets.Core.Game.Shop.Container.NotifyContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Shop.Container
{
    public class NotifyContainer : MonoBehaviour
    {
        public GameObject NotifyCountGO;
        public CustomText NotifyCount;

        [Space]
        public GameObject NotifyIconGO;
        public Image NotifyIcon;

        // PORTED_RVA: 0x49f9224
        public void SetActiveCount(bool isActive)
        {
            if (NotifyCountGO == null)
            {
                return;
            }
            if (NotifyCountGO.activeSelf != isActive)
            {
                NotifyCountGO.SetActive(isActive);
            }
        }

        // PORTED_RVA: 0x49f92b4
        public void SetCount(double count)
        {
            if (NotifyCount != null)
            {
                NotifyCount.text = count.ToString();
            }
        }

        // PORTED_RVA: 0x49f9350
        public void SetActiveIcon(bool isActive)
        {
            if (NotifyIconGO == null)
            {
                return;
            }
            if (NotifyIconGO.activeSelf != isActive)
            {
                NotifyIconGO.SetActive(isActive);
            }
        }

        // PORTED_RVA: 0x49f93e0
        public void SetIcon(Sprite spriteItem)
        {
            if (NotifyIcon != null)
            {
                NotifyIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x49f9478
        public NotifyContainer()
        {
        }
    }
}

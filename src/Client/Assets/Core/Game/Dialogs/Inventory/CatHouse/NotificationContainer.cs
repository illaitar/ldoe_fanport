// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.NotificationContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Extensions;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class NotificationContainer : MonoBehaviour
    {
        public GameObject NotificationGo;
        public CustomText NotificationText;
        public AlphaAnimation NotificationAnimation;

        // PORTED_RVA: 0x516f044
        public void ShowNotification(string notificationLabel)
        {
            NotificationText.SetText(notificationLabel);
            NotificationGo.SetSafeActive(true);
            NotificationAnimation.Play(false, false);
            NotificationAnimation.AddOnFinish(HideOnFinish);
        }

        // PORTED_RVA: 0x51712f4
        private void HideOnFinish(TweenAnimation anim)
        {
            HideNotification();
        }

        // PORTED_RVA: 0x516ec24
        public void HideNotification()
        {
            NotificationGo.SetSafeActive(false);
            NotificationAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x51712f8
        public NotificationContainer()
        {
        }
    }
}

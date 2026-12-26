// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Notifications.Containers.NotificationsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Notifications.Containers
{
    public class NotificationsDialogContainer : MonoBehaviour
    {
        public List<NotificationItemController> Items;

        // PORTED_RVA: 0x4f803dc
        public NotificationsDialogContainer()
        {
        }
    }
}

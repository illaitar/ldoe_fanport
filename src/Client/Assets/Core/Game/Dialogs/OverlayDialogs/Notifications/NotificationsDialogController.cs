// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Notifications.NotificationsDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.Notifications.Containers;
using Assets.Core.Manager.Notifications;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Notifications
{
    public class NotificationsDialogController : YesNoDialog
    {
        public NotificationsDialogContainer Container;

        // PORTED_RVA: 0x4f7fbec
        protected override void OnInit()
        {
            base.OnInit();
            int index = 0;
            foreach (string key in _manager.References.Notifications.Keys)
            {
                INotificationDescription notificationDescription = _manager.References.Notifications.Get<INotificationDescription>(key);
                if (index >= Container.Items.Count)
                {
                    NotificationItemController item = Object.Instantiate(Container.Items[0], Container.Items[0].transform.parent);
                    Container.Items.Add(item);
                }

                Container.Items[index].Init(_manager, key, notificationDescription.Description);
                index++;
            }
        }

        // PORTED_RVA: 0x4f7fffc
        protected override void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
            foreach (NotificationItemController item in Container.Items)
            {
                item.Apply();
            }
        }

        // PORTED_RVA: 0x4f8013c
        protected override void OnShow()
        {
            foreach (NotificationItemController item in Container.Items)
            {
                item.UpdateState();
            }
        }

        // PORTED_RVA: 0x4f80270
        public override void Dispose()
        {
            base.Dispose();
            foreach (NotificationItemController item in Container.Items)
            {
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x4f803cc
        public NotificationsDialogController()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Manager.Notifications.DefferedSetInboxNotificationDescription
namespace Assets.Core.Manager.Notifications
{
    public class DefferedSetInboxNotificationDescription : global::Assets.Core.Manager.Notifications.NotificationDescription
    {
        private const string Category = "deffered_set";

        // PORTED_RVA: 0x5829cd0
        public DefferedSetInboxNotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5829d3c
        public override bool Check(global::Assets.Core.Manager.GameManager gameManager)
        {
            foreach (global::Assets.Core.Models.Shop.ShopInboxItem.IShopInboxItem item in gameManager.Player.ShopInbox.Items)
            {
                if (item is global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxDefferedSetItem defferedSetItem)
                {
                    return defferedSetItem.RestTimeToNearestTs(gameManager.References, gameManager.TsNow.Now) > 0;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x582a02c
        public override global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager)
        {
            if (!Check(gameManager))
            {
                return _leftNotificationBuild;
            }

            global::Assets.Core.Manager.Notifications.Notification[] notifications = new global::Assets.Core.Manager.Notifications.Notification[]
            {
                new global::Assets.Core.Manager.Notifications.Notification(Category, Id, Title, Text, GetDelay(gameManager), "deffered_set.complete", "notifications_deffered_set_title", Description)
            };
            return new global::Framework.Legacy.Core.Either.Right<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>>(notifications);
        }

        // PORTED_RVA: 0x582a1f0
        public override long GetDelay(global::Assets.Core.Manager.GameManager gameManager)
        {
            foreach (global::Assets.Core.Models.Shop.ShopInboxItem.IShopInboxItem item in gameManager.Player.ShopInbox.Items)
            {
                if (item is global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxDefferedSetItem defferedSetItem)
                {
                    int restTime = defferedSetItem.RestTimeToNearestTs(gameManager.References, gameManager.TsNow.Now);
                    return (long)global::System.TimeSpan.FromSeconds(restTime).TotalMilliseconds;
                }
            }

            return 0L;
        }
    }
}

// PORTED_CLASS: Assets.Core.Manager.Notifications.NotificationDescription
using Extensions;

namespace Assets.Core.Manager.Notifications
{
    public abstract class NotificationDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.Notifications.INotificationDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58281cc
        protected static readonly global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> _leftNotificationBuild =
            new global::Framework.Legacy.Core.Either.Left<bool, global::System.Collections.Generic.List<global::Assets.Core.Manager.Notifications.Notification>>(false);

        // PORTED_RVA: 0x5828064
        public string Description { get; }

        // PORTED_RVA: 0x582806c
        public bool IsDefaultEnabled { get; }

        // PORTED_RVA: 0x5828074
        public string Title { get; }

        // PORTED_RVA: 0x582807c
        public string Text { get; }

        // PORTED_RVA: 0x5828084
        protected NotificationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsDefaultEnabled = descrNode.GetBool("default_enabled", false);
            Title = descrNode.GetString("title", "");
            Text = descrNode.GetString("text", "");
            Description = descrNode.GetString("description", "");
        }

        public abstract bool Check(global::Assets.Core.Manager.GameManager gameManager);

        public abstract long GetDelay(global::Assets.Core.Manager.GameManager gameManager);

        public abstract global::Framework.Legacy.Core.Either.IEither<bool, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Manager.Notifications.Notification>> BuildNotifications(global::Assets.Core.Manager.GameManager gameManager);
    }
}

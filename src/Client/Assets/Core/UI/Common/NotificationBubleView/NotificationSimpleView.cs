using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.UI.Common.NotificationBubleView
{
    public class NotificationSimpleView : ViewBase, INotificationSimpleView
    {
        // PORTED_RVA: 0x53f0760
        public void Draw(bool isActive)
        {
            GameObject.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x53f0780
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x53f0784
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x53f0788
        public NotificationSimpleView()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.Gui.LocationNotifications.LocationNotificationModelView
namespace Assets.Core.Game.Battle.Gui.LocationNotifications
{
    public class LocationNotificationModelView
    {
        // PORTED_RVA: 0x4ca1c34
        // PORTED_RVA: 0x4ca2798
        public event global::System.Action<global::UnityEngine.Transform, global::UnityEngine.Vector3, string, string> ShowNotification;

        // PORTED_RVA: 0x4ca1ce4
        // PORTED_RVA: 0x4ca2848
        public event global::System.Action<global::UnityEngine.Transform> HideNotification;

        // PORTED_RVA: 0x4ca28f8
        public bool Show(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 offset, string label = "", string icon = "")
        {
            global::System.Action<global::UnityEngine.Transform, global::UnityEngine.Vector3, string, string> showNotification = ShowNotification;
            if (showNotification != null)
            {
                showNotification(transform, offset, label, icon);
            }
            return showNotification != null;
        }

        // PORTED_RVA: 0x4ca2924
        public bool Hide(global::UnityEngine.Transform transform)
        {
            global::System.Action<global::UnityEngine.Transform> hideNotification = HideNotification;
            if (hideNotification != null)
            {
                hideNotification(transform);
            }
            return hideNotification != null;
        }

        // PORTED_RVA: 0x4ca2950
        public LocationNotificationModelView()
        {
        }
    }
}

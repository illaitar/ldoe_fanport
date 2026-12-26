// PORTED_CLASS: Assets.Core.Game.Battle.Gui.LocationNotifications.LocationNotificationManager
namespace Assets.Core.Game.Battle.Gui.LocationNotifications
{
    public class LocationNotificationManager
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.BattleUiContainer _uiContainer;
        private readonly global::System.Collections.Generic.IDictionary<global::UnityEngine.Transform, global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController> _notifications;

        // PORTED_RVA: 0x4ca1a80
        public LocationNotificationManager(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleUiContainer uiContainer)
        {
            _manager = manager;
            _uiContainer = uiContainer;
            _notifications = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController>();
        }

        // PORTED_RVA: 0x4ca1b38
        public void Init()
        {
            _manager.ModelView.LocationNotificationModelView.ShowNotification += OnShowNotification;
            _manager.ModelView.LocationNotificationModelView.HideNotification += OnHideNotification;
        }

        // PORTED_RVA: 0x4ca1d94
        private void OnShowNotification(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 offset, string label, string icon)
        {
            if (!_notifications.TryGetValue(transform, out global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController notify))
            {
                notify = InstantiateNotify(transform, offset, label, icon);
                _notifications.Add(transform, notify);
            }
        }

        // PORTED_RVA: 0x4ca1fd8
        private void OnHideNotification(global::UnityEngine.Transform transform)
        {
            TryToRemoveNotification(transform);
        }

        // PORTED_RVA: 0x4ca1f20
        private global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController InstantiateNotify(global::UnityEngine.Transform followTransform, global::UnityEngine.Vector3 offset, string label = "", string icon = "")
        {
            global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController notify = CreateNotifyMarker();
            notify.Show(followTransform, 1f, offset);
            if (!string.IsNullOrEmpty(label))
            {
                SetLabel(notify, label);
            }
            else if (!string.IsNullOrEmpty(icon))
            {
                SetIcon(notify, icon);
            }
            return notify;
        }

        // PORTED_RVA: 0x4ca21c0
        private void SetLabel(global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController notify, string label)
        {
            notify.Container.TextLabel.enabled = true;
            notify.Container.ImageAttention.enabled = false;
            notify.Container.TextLabel.text = label;
        }

        // PORTED_RVA: 0x4ca2234
        private void SetIcon(global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController notify, string icon)
        {
            global::UnityEngine.Sprite sprite = _manager.LoadManager.GetSprite(icon);
            if (sprite == null)
            {
                return;
            }
            notify.Container.TextLabel.enabled = false;
            notify.Container.ImageAttention.enabled = true;
            notify.SetIcon(sprite);
        }

        // PORTED_RVA: 0x4ca211c
        private global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController CreateNotifyMarker()
        {
            global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController notify =
                _manager.CacheManager.Take<global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController>(global::Assets.Core.Manager.CacheType.Object, "radio_notify");
            notify.Init(_manager, _uiContainer.MainCanvas, _uiContainer.MainCamera);
            return notify;
        }

        // PORTED_RVA: 0x4ca1fdc
        private void TryToRemoveNotification(global::UnityEngine.Transform transform)
        {
            if (_notifications.TryGetValue(transform, out global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController notify))
            {
                notify.Dispose();
                _notifications.Remove(transform);
            }
        }

        // PORTED_RVA: 0x4ca2328
        public void Dispose()
        {
            _manager.ModelView.LocationNotificationModelView.ShowNotification -= OnShowNotification;
            _manager.ModelView.LocationNotificationModelView.HideNotification -= OnHideNotification;
            foreach (global::Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController notify in _notifications.Values)
            {
                notify.Dispose();
            }
            _notifications.Clear();
        }
    }
}

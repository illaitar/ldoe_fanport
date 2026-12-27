// PORTED_CLASS: Assets.Core.Models.Sync.Notifications.SideNotificationModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Notifications
{
    public class SideNotificationModel : global::Assets.Core.Models.Model.IModel, global::Assets.Core.Models.SerializableModels.ISerializableObject
    {
        private readonly global::System.Collections.Generic.Queue<global::System.ValueTuple<global::Assets.Core.Models.Sync.Notifications.Space, global::Assets.Core.Models.Sync.Notifications.NotifyChannel, double, string, object[]>> _oncomingNotifications;
        private readonly global::Assets.Core.Models.Sync.Settings.SideNotificationsSettingsModel _settings;
        private readonly global::Core.Sync.ViewDescriptions.NotificationSettingsViewDescription _preferences;
        private readonly global::Assets.Core.Models.TsNow.ITsNow _time;

        // PORTED_RVA: 0x5bac6d8
        // PORTED_RVA: 0x5bac774
        public event global::System.Action NotificationAdded;

        public bool HasNotifications
        {
            // PORTED_RVA: 0x5bacd04
            get => _oncomingNotifications.Count > 0;
        }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5bacd54
            get => false;
        }

        // PORTED_RVA: 0x5bac810
        public SideNotificationModel(global::Assets.Core.Models.Sync.Settings.SideNotificationsSettingsModel settings, global::Assets.Core.Models.TsNow.ITsNow time, global::Core.Sync.ViewDescriptions.NotificationSettingsViewDescription preferences)
        {
            _settings = settings;
            _time = time;
            _preferences = preferences;
            _oncomingNotifications = new global::System.Collections.Generic.Queue<global::System.ValueTuple<global::Assets.Core.Models.Sync.Notifications.Space, global::Assets.Core.Models.Sync.Notifications.NotifyChannel, double, string, object[]>>(8);
        }

        // PORTED_RVA: 0x5bac8e0
        public global::System.ValueTuple<global::Assets.Core.Models.Sync.Notifications.Space, global::Assets.Core.Models.Sync.Notifications.NotifyChannel, global::UnityEngine.Color, string> PeekNotification()
        {
            while (_oncomingNotifications.Count > 0)
            {
                var (space, channel, expireTime, message, args) = _oncomingNotifications.Peek();
                if (_settings.CheckEnabledChannel(channel) && expireTime > _time.Now)
                {
                    global::UnityEngine.Color color = _preferences.GetColor(channel);
                    if (args != null)
                    {
                        message = string.Format(message, args);
                    }
                    return (space, channel, color, message);
                }
                _oncomingNotifications.Dequeue();
            }
            return default;
        }

        // PORTED_RVA: 0x5bacae8
        public void Dequeue() => _oncomingNotifications.Dequeue();

        // PORTED_RVA: 0x5bacb48
        public void Notify(global::Assets.Core.Models.Sync.Notifications.Space space, global::Assets.Core.Models.Sync.Notifications.NotifyChannel channel, string message)
        {
            NotifyFormat(space, channel, message, null);
        }

        // PORTED_RVA: 0x5bacb50
        public void NotifyFormat(global::Assets.Core.Models.Sync.Notifications.Space space, global::Assets.Core.Models.Sync.Notifications.NotifyChannel channel, string message, params object[] args)
        {
            _oncomingNotifications.Enqueue((space, channel, _time.Now + _preferences.Timeout, message, args));
            NotificationAdded?.Invoke();
        }

        // PORTED_RVA: 0x5baccb4
        public void Clear() => _oncomingNotifications.Clear();

        // PORTED_RVA: 0x5bacd5c
        public void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
        }
    }
}

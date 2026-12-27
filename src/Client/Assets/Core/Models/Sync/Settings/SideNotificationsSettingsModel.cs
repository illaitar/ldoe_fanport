// PORTED_CLASS: Assets.Core.Models.Sync.Settings.SideNotificationsSettingsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Sync.Settings
{
    public class SideNotificationsSettingsModel : global::Assets.Core.Models.Model.IModel, global::Assets.Core.Models.SerializableModels.ISerializableObject, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.Sync.Settings.Setting>, global::System.Collections.IEnumerable
    {
        private readonly global::Assets.Core.Models.Sync.IntFlagModel _enabledChannels;
        private readonly global::Assets.Core.Models.Sync.Settings.ResourceSliderSetting _opacitySetting;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Sync.Settings.Setting> _settingsOrder;

        public float Opacity
        {
            // PORTED_RVA: 0x5bab898
            get => _opacitySetting.Amount / 100f;
        }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5bab8c4
            get => false;
        }

        // PORTED_RVA: 0x5baa82c
        public SideNotificationsSettingsModel()
        {
            _enabledChannels = new global::Assets.Core.Models.Sync.IntFlagModel("channels", -1);
            _settingsOrder = new global::System.Collections.Generic.List<global::Assets.Core.Models.Sync.Settings.Setting>(20);

            AddSetting(new global::Assets.Core.Models.Sync.Settings.LabelSetting("sync_notifications_settings_name"));
            _opacitySetting = AddSetting(new global::Assets.Core.Models.Sync.Settings.ResourceSliderSetting("opacity_ns", 50f, 100f, 1f, 100f, "sync_notifications_opacity_name", true));
            AddSetting(new global::Assets.Core.Models.Sync.Settings.BoolFlagPrefsSetting("notify_in_single", true, "sync_sync_in_single_notifications_name"));
            AddSetting(new global::Assets.Core.Models.Sync.Settings.BoolFlagPrefsSetting("notify_in_sync", true, "sync_single_in_sync_notifications_name"));
            AddSetting(new global::Assets.Core.Models.Sync.Settings.BoolFlagPrefsSetting("notify_sound", true, "sync_sound_settings_name"));

            var clanGroup = AddSetting(new global::Assets.Core.Models.Sync.Settings.ColoredToggleGroupSetting(_enabledChannels, "sync_clan_notification_group_name", new global::UnityEngine.Color(0f, 1f, 0f, 1f)));
            clanGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.ClanJoin, _enabledChannels, "sync_clan_notification_player_joined_left_clan_name")));
            clanGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.ClanOnline, _enabledChannels, "sync_clan_notification_clan_member_online_offline_name")));

            var friendsGroup = AddSetting(new global::Assets.Core.Models.Sync.Settings.ColoredToggleGroupSetting(_enabledChannels, "sync_friends_notification_group_name", new global::UnityEngine.Color(0.25f, 0.55f, 1f, 1f)));
            friendsGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.FriendJoin, _enabledChannels, "sync_friends_notification_player_invite_name")));
            friendsGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.FriendOnline, _enabledChannels, "sync_friends_notification_friend_online_offline_name")));

            var tasksGroup = AddSetting(new global::Assets.Core.Models.Sync.Settings.ColoredToggleGroupSetting(_enabledChannels, "sync_tasks_notification_group_name", new global::UnityEngine.Color(1f, 1f, 1f, 1f)));
            tasksGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.Contract, _enabledChannels, "sync_tasks_notification_contract_complete_name")));

            var tradeGroup = AddSetting(new global::Assets.Core.Models.Sync.Settings.ColoredToggleGroupSetting(_enabledChannels, "sync_trade_notification_group_name", new global::UnityEngine.Color(1f, 235f / 255f, 4f / 255f, 1f)));
            tradeGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.StallPurchase, _enabledChannels, "sync_trade_notification_purchase_name")));
            tradeGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.StallLike, _enabledChannels, "sync_trade_notification_like_name")));
            tradeGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.StorageRent, _enabledChannels, "sync_rent_notification_group_name")));

            var flatGroup = AddSetting(new global::Assets.Core.Models.Sync.Settings.ColoredToggleGroupSetting(_enabledChannels, "sync_flat_notification_name", new global::UnityEngine.Color(198f / 255f, 143f / 255f, 1f, 1f)));
            flatGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.ApartmentVisit, _enabledChannels, "sync_flat_notification_visitor_name")));
            flatGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.ApartmentLike, _enabledChannels, "sync_flat_notification_like_name")));

            var pvpGroup = AddSetting(new global::Assets.Core.Models.Sync.Settings.ColoredToggleGroupSetting(_enabledChannels, "sync_notification_pvp_group", new global::UnityEngine.Color(185f / 255f, 43f / 255f, 43f / 255f, 1f)));
            pvpGroup.Add(AddSetting(new global::Assets.Core.Models.Sync.Settings.ToggleIntFlagSetting((int)global::Assets.Core.Models.Sync.Notifications.NotifyChannel.PvpKill, _enabledChannels, "sync_notification_pvp_name")));
        }

        // PORTED_RVA: 0x6850418
        private T AddSetting<T>(T setting) where T : global::Assets.Core.Models.Sync.Settings.Setting
        {
            _settingsOrder.Add(setting);
            return setting;
        }

        // PORTED_RVA: 0x5bab870
        public bool CheckEnabledChannel(global::Assets.Core.Models.Sync.Notifications.NotifyChannel channel)
        {
            return (_enabledChannels.Value & (int)channel) != 0;
        }

        // PORTED_RVA: 0x5bab6e8
        public global::System.Collections.Generic.IEnumerator<global::Assets.Core.Models.Sync.Settings.Setting> GetEnumerator()
        {
            return _settingsOrder.GetEnumerator();
        }

        // PORTED_RVA: 0x5bab8c0
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x5bab8cc
        public void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
        }
    }
}

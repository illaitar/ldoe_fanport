// PORTED_CLASS: Assets.Core.Manager.Notifications.Notification
namespace Assets.Core.Manager.Notifications
{
    public struct Notification
    {
        // PORTED_RVA: 0x5827e44
        public string Category { get; }

        // PORTED_RVA: 0x5827e4c
        public string Id { get; }

        // PORTED_RVA: 0x5827e54
        public string Title { get; }

        // PORTED_RVA: 0x5827e5c
        public string Text { get; }

        // PORTED_RVA: 0x5827e64
        public string ChannelId { get; }

        // PORTED_RVA: 0x5827e6c
        public string ChannelName { get; }

        // PORTED_RVA: 0x5827e74
        public string ChannelDescription { get; }

        // PORTED_RVA: 0x5827e7c
        public long Delay { get; }

        // PORTED_RVA: 0x5827e84
        public Notification(string category, string id, string title, string text, long delay, string channelId, string channelNameTerm, string channelDescriptionTerm)
        {
            Category = category;
            Id = id;
            Title = global::I2.Loc.LocalizationManager.GetTermTranslation(title);
            Text = global::I2.Loc.LocalizationManager.GetTermTranslation(text);
            Delay = global::System.Math.Max(20000L, delay);
            ChannelId = channelId;
            ChannelName = global::I2.Loc.LocalizationManager.GetTermTranslation(channelNameTerm);
            ChannelDescription = global::I2.Loc.LocalizationManager.GetTermTranslation(channelDescriptionTerm);
        }
    }
}

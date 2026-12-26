// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadTabContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class TrophyRoadTabContainer : Button
    {
        [Serializable]
        public new sealed class UxmlSerializedData : Button.UxmlSerializedData
        {
            // PORTED_RVA: 0x4da498c
            public override object CreateInstance()
            {
                return new TrophyRoadTabContainer();
            }

            // PORTED_RVA: 0x4da49dc
            public UxmlSerializedData()
            {
            }
        }

        public VisualElement Mask { get; private set; }
        public VisualElement Line { get; private set; }
        public VisualElement Icon { get; private set; }
        public Label Text { get; private set; }
        public VisualElement NotificationAnchor { get; private set; }
        public VisualElement NotificationGift { get; private set; }
        public VisualElement NotificationNew { get; private set; }
        public DeferredCall NotificationsCall { get; private set; }

        // PORTED_RVA: 0x4da46dc
        public void Build()
        {
            Mask = this.Q<VisualElement>("tab-mask");
            Line = this.Q<VisualElement>("tab-line");
            Icon = this.Q<VisualElement>("tab-icon");
            Text = this.Q<Label>("tab-text");
            NotificationAnchor = this.Q<VisualElement>("tab-notification-anchor");
            NotificationGift = this.Q<VisualElement>("tab-notification-gift");
            NotificationNew = this.Q<VisualElement>("tab-notification-new");
            NotificationsCall = new DeferredCall(this);
        }

        // PORTED_RVA: 0x4da4934
        public TrophyRoadTabContainer()
        {
            iconImage = Background.FromTexture2D(null);
        }
    }
}

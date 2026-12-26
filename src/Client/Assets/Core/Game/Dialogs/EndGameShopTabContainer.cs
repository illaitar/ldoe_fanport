// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopTabContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Kefir.Unity.UIToolkitQuery;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class EndGameShopTabContainer : Button
    {
        [Serializable]
        public new sealed class UxmlSerializedData : Button.UxmlSerializedData
        {
            // PORTED_RVA: 0x4d6d60c
            public override object CreateInstance()
            {
                return new EndGameShopTabContainer();
            }

            // PORTED_RVA: 0x4d6d604
            public UxmlSerializedData()
            {
            }
        }

        [Query("egs-tab__item")]
        private VisualElement _icon;
        [Query("egs-tab__label-region-name")]
        private LocalizedLabel _text;
        [Query("egs-tab__notify")]
        private VisualElement _notify;
        [Query("egs-tab__text-1")]
        private Label _notifyCount;

        // PORTED_RVA: 0x4d6d304
        public VisualElement Icon => _icon ??= this.Q<VisualElement>("egs-tab__item");

        // PORTED_RVA: 0x4d6d3b0
        public LocalizedLabel Text => _text ??= this.Q<LocalizedLabel>("egs-tab__label-region-name");

        // PORTED_RVA: 0x4d6d45c
        public VisualElement Notify => _notify ??= this.Q<VisualElement>("egs-tab__notify");

        // PORTED_RVA: 0x4d6d508
        public Label NotifyCount => _notifyCount ??= this.Q<Label>("egs-tab__text-1");

        // PORTED_RVA: 0x4d6d5b4
        public EndGameShopTabContainer()
        {
        }
    }
}

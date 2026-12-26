// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopBannerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class EndGameShopBannerContainer : VisualElement
    {
        [Serializable]
        public new sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4d5a5f0
            public override object CreateInstance() => new EndGameShopBannerContainer();

            // PORTED_RVA: 0x4d5a640
            public UxmlSerializedData()
            {
            }
        }

        private LocalizedLabel _text;

        // PORTED_RVA: 0x4d5a4ec
        public LocalizedLabel Text => _text ??= this.Q<LocalizedLabel>("egs-banner__text");

        // PORTED_RVA: 0x4d5a598
        public EndGameShopBannerContainer()
        {
        }
    }
}

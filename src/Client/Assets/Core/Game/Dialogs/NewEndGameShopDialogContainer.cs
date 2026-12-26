// PORTED_CLASS: Assets.Core.Game.Dialogs.NewEndGameShopDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Kefir.Unity.UIToolkitQuery;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class NewEndGameShopDialogContainer : UiToolkitWindowContainer
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4d6ed1c
            public override object CreateInstance()
            {
                return new NewEndGameShopDialogContainer();
            }

            // PORTED_RVA: 0x4d6ed6c
            public UxmlSerializedData()
            {
            }
        }

        [Query("root")]
        private VisualElement _root;
        [Query("body")]
        private VisualElement _body;
        [Query("scroll-view")]
        private ScrollView _scroll;
        [Query("blocks")]
        private VisualElement _blocks;
        [Query("bottom-panel")]
        private VisualElement _bottomPanel;
        [Query("banner")]
        private VisualElement _banner;
        [Query("banner-track")]
        private VisualElement _bannerTrack;
        [Query("banner-dots")]
        private VisualElement _bannerDots;
        [Query("btn-info")]
        private Button _infoButton;
        [Query("egs-currency")]
        private VisualElement _currency;
        [Query("egs-currency__bg")]
        private VisualElement _currencyClickArea;
        [Query("egs-currency__count")]
        private Label _currencyCount;
        [Query("label-region-lock")]
        private LocalizedLabel _lockLabel;

        public VisualTreeAsset TabTemplate { get; private set; }
        public VisualTreeAsset BannerTemplate { get; private set; }
        public Dictionary<string, Stack<VisualElement>> BlockStocks { get; }
        public Dictionary<string, List<(string rigKey, string settingsId)>> BlockCardPreviews { get; }
        public Stack<EndGameShopTabContainer> TabStock { get; }
        public Stack<EndGameShopBannerContainer> BannerStock { get; }
        internal UiToolkitPreviewRigPool RigPool { get; }
        public VisualElement BlockListSpacer { get; }
        public ScrollViewViewport BlocksViewport { get; private set; }
        internal ScrollViewGlide BlocksGlide { get; private set; }
        public FrameTick PrewarmTick { get; private set; }

        // PORTED_RVA: 0x4d61ed4
        public VisualElement Root => _root ??= this.Q<VisualElement>("root");

        // PORTED_RVA: 0x4d61934
        public VisualElement Body => _body ??= this.Q<VisualElement>("body");

        // PORTED_RVA: 0x4d619e0
        public ScrollView Scroll => _scroll ??= this.Q<ScrollView>("scroll-view");

        // PORTED_RVA: 0x4d6e878
        public VisualElement Blocks => _blocks ??= this.Q<VisualElement>("blocks");

        // PORTED_RVA: 0x4d6231c
        public VisualElement BottomPanel => _bottomPanel ??= this.Q<VisualElement>("bottom-panel");

        // PORTED_RVA: 0x4d6e924
        public VisualElement Banner => _banner ??= this.Q<VisualElement>("banner");

        // PORTED_RVA: 0x4d6e9d0
        public VisualElement BannerTrack => _bannerTrack ??= this.Q<VisualElement>("banner-track");

        // PORTED_RVA: 0x4d6ea7c
        public VisualElement BannerDots => _bannerDots ??= this.Q<VisualElement>("banner-dots");

        // PORTED_RVA: 0x4d63c60
        public Button InfoButton => _infoButton ??= this.Q<Button>("btn-info");

        // PORTED_RVA: 0x4d637fc
        public VisualElement Currency => _currency ??= this.Q<VisualElement>("egs-currency");

        // PORTED_RVA: 0x4d636a4
        public VisualElement CurrencyClickArea => _currencyClickArea ??= this.Q<VisualElement>("egs-currency__bg");

        // PORTED_RVA: 0x4d63750
        public Label CurrencyCount => _currencyCount ??= this.Q<Label>("egs-currency__count");

        // PORTED_RVA: 0x4d623c8
        public LocalizedLabel LockLabel => _lockLabel ??= this.Q<LocalizedLabel>("label-region-lock");

        // PORTED_RVA: 0x4d6e684
        protected override void OnBind()
        {
            TabTemplate = FindTemplate("EndGameShopTab");
            BannerTemplate = FindTemplate("EndGameShopBanner");
            PrewarmTick = new FrameTick(this);
            if (Scroll != null && Blocks != null)
            {
                Scroll.AddManipulator(new MouseDragScrollManipulator());
                BlocksGlide = new ScrollViewGlide(Scroll, VirtualListAxis.Horizontal);
                BlocksViewport = new ScrollViewViewport(Scroll, VirtualListAxis.Horizontal, Blocks);
            }
        }

        // PORTED_RVA: 0x4d6eb28
        public NewEndGameShopDialogContainer()
        {
            BlockStocks = new Dictionary<string, Stack<VisualElement>>();
            BlockCardPreviews = new Dictionary<string, List<(string rigKey, string settingsId)>>();
            TabStock = new Stack<EndGameShopTabContainer>();
            BannerStock = new Stack<EndGameShopBannerContainer>();
            RigPool = new UiToolkitPreviewRigPool();
            BlockListSpacer = new VirtualListSpacer();
        }
    }
}

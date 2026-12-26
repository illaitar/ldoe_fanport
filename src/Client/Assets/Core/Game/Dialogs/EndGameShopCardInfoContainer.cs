// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopCardInfoContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Kefir.Unity.UIToolkitQuery;
using UIToolkit.Library.Tweens;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class EndGameShopCardInfoContainer : UiToolkitWindowContainer, IUiToolkitPreviewPlacements
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            [SerializeReference]
            [UxmlObjectReference("preview-rewards")]
            private List<UiToolkitPreviewRewardPlacement.UxmlSerializedData> PreviewRewards;
            [SerializeField]
            private UiToolkitPreviewPlacement PreviewChar;
            [SerializeField]
            private UiToolkitPreviewPlacement PreviewBike;
            [SerializeField]
            private UiToolkitPreviewPlacement PreviewPuppy;
            [SerializeField]
            private UiToolkitPreviewPlacement PreviewFurniture;
            [SerializeField]
            private UiToolkitPreviewPlacement PreviewWeapon;
            [SerializeField]
            private UiToolkitPreviewPlacement PreviewDogEquipment;
            [SerializeField]
            private UiToolkitPreviewPlacement PreviewAtv;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewRewards_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewChar_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewBike_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewPuppy_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewFurniture_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewWeapon_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewDogEquipment_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewAtv_UxmlAttributeFlags;

            // PORTED_RVA: 0x4d55998
            [Conditional("UNITY_EDITOR")]
            [RegisterUxmlCache]
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new[]
                {
                    new UxmlAttributeNames("PreviewChar", "preview-char", null, Array.Empty<string>()),
                    new UxmlAttributeNames("PreviewBike", "preview-bike", null, Array.Empty<string>()),
                    new UxmlAttributeNames("PreviewPuppy", "preview-puppy", null, Array.Empty<string>()),
                    new UxmlAttributeNames("PreviewFurniture", "preview-furniture", null, Array.Empty<string>()),
                    new UxmlAttributeNames("PreviewWeapon", "preview-weapon", null, Array.Empty<string>()),
                    new UxmlAttributeNames("PreviewDogEquipment", "preview-dog-equipment", null, Array.Empty<string>()),
                    new UxmlAttributeNames("PreviewAtv", "preview-atv", null, Array.Empty<string>()),
                    new UxmlAttributeNames("PreviewRewards", "preview-rewards", null, Array.Empty<string>())
                });
            }

            // PORTED_RVA: 0x4d56094
            public override object CreateInstance()
            {
                return new EndGameShopCardInfoContainer();
            }

            // PORTED_RVA: 0x4d560e4
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                EndGameShopCardInfoContainer container = (EndGameShopCardInfoContainer)obj;
                if (ShouldWriteAttributeValue(PreviewChar_UxmlAttributeFlags))
                {
                    container.PreviewChar = PreviewChar;
                }
                if (ShouldWriteAttributeValue(PreviewBike_UxmlAttributeFlags))
                {
                    container.PreviewBike = PreviewBike;
                }
                if (ShouldWriteAttributeValue(PreviewPuppy_UxmlAttributeFlags))
                {
                    container.PreviewPuppy = PreviewPuppy;
                }
                if (ShouldWriteAttributeValue(PreviewFurniture_UxmlAttributeFlags))
                {
                    container.PreviewFurniture = PreviewFurniture;
                }
                if (ShouldWriteAttributeValue(PreviewWeapon_UxmlAttributeFlags))
                {
                    container.PreviewWeapon = PreviewWeapon;
                }
                if (ShouldWriteAttributeValue(PreviewDogEquipment_UxmlAttributeFlags))
                {
                    container.PreviewDogEquipment = PreviewDogEquipment;
                }
                if (ShouldWriteAttributeValue(PreviewAtv_UxmlAttributeFlags))
                {
                    container.PreviewAtv = PreviewAtv;
                }
                if (ShouldWriteAttributeValue(PreviewRewards_UxmlAttributeFlags))
                {
                    List<UiToolkitPreviewRewardPlacement> list = new List<UiToolkitPreviewRewardPlacement>();
                    if (PreviewRewards != null)
                    {
                        for (int i = 0; i < PreviewRewards.Count; i++)
                        {
                            UiToolkitPreviewRewardPlacement.UxmlSerializedData itemData = PreviewRewards[i];
                            if (itemData != null)
                            {
                                UiToolkitPreviewRewardPlacement placement = (UiToolkitPreviewRewardPlacement)itemData.CreateInstance();
                                itemData.Deserialize(placement);
                                list.Add(placement);
                            }
                            else
                            {
                                list.Add(null);
                            }
                        }
                    }
                    container.PreviewRewards = list;
                }
            }

            // PORTED_RVA: 0x4d566a8
            public UxmlSerializedData()
            {
            }
        }

        [Query("animations")]
        private TweenAnimationElement _animations;
        [Query("background")]
        private VisualElement _backdrop;
        [Query("window-area")]
        private VisualElement _windowArea;
        [Query("root")]
        private VisualElement _window;
        [Query("egs-currency")]
        private VisualElement _currency;
        [Query("egs-currency__bg")]
        private VisualElement _currencyClickArea;
        [Query("egs-currency__count")]
        private Label _currencyCount;
        [Query("title")]
        private Label _title;
        [Query("subtitle")]
        private Label _subtitle;
        [Query("txt-description")]
        private Label _description;
        [Query("image-upgrade-item")]
        private VisualElement _upgradeImage;
        [Query("preview3d")]
        private VisualElement _preview3d;
        [Query("reward-preview")]
        private VisualElement _rewardPreview;
        [Query("rotator")]
        private VisualElement _rotator;
        [Query("model-renderer")]
        private VisualElement _previewTexture;
        [Query("image-root")]
        private VisualElement _previewImageRoot;
        [Query("image-2")]
        private VisualElement _previewImage;
        [Query("amount")]
        private Label _previewAmount;
        [Query("preview-loading")]
        private VisualElement _previewLoading;
        [Query("txt-spetial-damage")]
        private VisualElement _elementalGroup;
        [Query("icon-dmg")]
        private VisualElement _elementalIcon;
        [Query("txt-dmg")]
        private Label _elementalDescription;
        [Query("mail-message-group")]
        private VisualElement _mailMessageGroup;
        [Query("txt-send-to-mail-message")]
        private LocalizedLabel _mailMessage;
        [Query("button-general-yellow")]
        private Button _buyButton;
        [Query("cost")]
        private Label _price;
        [Query("icon-13")]
        private VisualElement _priceIcon;
        [Query("txt-lock")]
        private Label _lockText;
        [Query("limit")]
        private Label _limit;

        // PORTED_RVA: 0x4d53fb8
        // PORTED_RVA: 0x4d53fcc
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewChar { get; set; }

        // PORTED_RVA: 0x4d53fe0
        // PORTED_RVA: 0x4d53ff8
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewBike { get; set; }

        // PORTED_RVA: 0x4d54010
        // PORTED_RVA: 0x4d54024
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewPuppy { get; set; }

        // PORTED_RVA: 0x4d54038
        // PORTED_RVA: 0x4d54050
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewFurniture { get; set; }

        // PORTED_RVA: 0x4d54068
        // PORTED_RVA: 0x4d5407c
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewWeapon { get; set; }

        // PORTED_RVA: 0x4d54090
        // PORTED_RVA: 0x4d540a8
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewDogEquipment { get; set; }

        // PORTED_RVA: 0x4d540c0
        // PORTED_RVA: 0x4d540d4
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewAtv { get; set; }

        // PORTED_RVA: 0x4d540e8
        // PORTED_RVA: 0x4d540f0
        [UxmlObjectReference("preview-rewards")]
        public List<UiToolkitPreviewRewardPlacement> PreviewRewards { get; set; } = new List<UiToolkitPreviewRewardPlacement>();

        // PORTED_RVA: 0x4d54100
        public List<EndGameShopStatView> Stats { get; } = new List<EndGameShopStatView>();

        // PORTED_RVA: 0x4d54484
        public TweenAnimationElement Animations => _animations ??= this.Q<TweenAnimationElement>("animations");

        // PORTED_RVA: 0x4d54530
        public VisualElement Backdrop => _backdrop ??= this.Q<VisualElement>("background");

        // PORTED_RVA: 0x4d545dc
        public VisualElement WindowArea => _windowArea ??= this.Q<VisualElement>("window-area");

        // PORTED_RVA: 0x4d54688
        public VisualElement Window => _window ??= this.Q<VisualElement>("root");

        // PORTED_RVA: 0x4d54734
        public VisualElement Currency => _currency ??= this.Q<VisualElement>("egs-currency");

        // PORTED_RVA: 0x4d547e0
        public VisualElement CurrencyClickArea => _currencyClickArea ??= this.Q<VisualElement>("egs-currency__bg");

        // PORTED_RVA: 0x4d5488c
        public Label CurrencyCount => _currencyCount ??= this.Q<Label>("egs-currency__count");

        // PORTED_RVA: 0x4d54938
        public Label Title => _title ??= this.Q<Label>("title");

        // PORTED_RVA: 0x4d549e4
        public Label Subtitle => _subtitle ??= this.Q<Label>("subtitle");

        // PORTED_RVA: 0x4d54a90
        public Label Description => _description ??= this.Q<Label>("txt-description");

        // PORTED_RVA: 0x4d54b3c
        public VisualElement UpgradeImage => _upgradeImage ??= this.Q<VisualElement>("image-upgrade-item");

        // PORTED_RVA: 0x4d54be8
        public VisualElement Preview3d => _preview3d ??= this.Q<VisualElement>("preview3d");

        // PORTED_RVA: 0x4d54c94
        public VisualElement RewardPreview => _rewardPreview ??= this.Q<VisualElement>("reward-preview");

        // PORTED_RVA: 0x4d54d40
        public VisualElement Rotator => _rotator ??= this.Q<VisualElement>("rotator");

        // PORTED_RVA: 0x4d54dec
        public VisualElement PreviewTexture => _previewTexture ??= this.Q<VisualElement>("model-renderer");

        // PORTED_RVA: 0x4d54e98
        public VisualElement PreviewImageRoot => _previewImageRoot ??= this.Q<VisualElement>("image-root");

        // PORTED_RVA: 0x4d54f44
        public VisualElement PreviewImage => _previewImage ??= this.Q<VisualElement>("image-2");

        // PORTED_RVA: 0x4d54ff0
        public Label PreviewAmount => _previewAmount ??= this.Q<Label>("amount");

        // PORTED_RVA: 0x4d5509c
        public VisualElement PreviewLoading => _previewLoading ??= this.Q<VisualElement>("preview-loading");

        // PORTED_RVA: 0x4d55148
        public VisualElement ElementalGroup => _elementalGroup ??= this.Q<VisualElement>("txt-spetial-damage");

        // PORTED_RVA: 0x4d551f4
        public VisualElement ElementalIcon => _elementalIcon ??= this.Q<VisualElement>("icon-dmg");

        // PORTED_RVA: 0x4d552a0
        public Label ElementalDescription => _elementalDescription ??= this.Q<Label>("txt-dmg");

        // PORTED_RVA: 0x4d5534c
        public VisualElement MailMessageGroup => _mailMessageGroup ??= this.Q<VisualElement>("mail-message-group");

        // PORTED_RVA: 0x4d553f8
        public LocalizedLabel MailMessage => _mailMessage ??= this.Q<LocalizedLabel>("txt-send-to-mail-message");

        // PORTED_RVA: 0x4d554a4
        public Button BuyButton => _buyButton ??= this.Q<Button>("button-general-yellow");

        // PORTED_RVA: 0x4d55550
        public Label Price => _price ??= this.Q<Label>("cost");

        // PORTED_RVA: 0x4d555fc
        public VisualElement PriceIcon => _priceIcon ??= this.Q<VisualElement>("icon-13");

        // PORTED_RVA: 0x4d556a8
        public Label LockText => _lockText ??= this.Q<Label>("txt-lock");

        // PORTED_RVA: 0x4d55754
        public Label Limit => _limit ??= this.Q<Label>("limit");

        // PORTED_RVA: 0x4d54108
        protected override void OnBind()
        {
            for (int i = 0; i <= 5; i++)
            {
                VisualElement element = this.Q<VisualElement>("stat-" + i.ToString());
                if (element != null)
                {
                    Stats.Add(new EndGameShopStatView(element));
                }
            }
        }

        // PORTED_RVA: 0x4d55800
        public EndGameShopCardInfoContainer()
        {
        }
    }
}

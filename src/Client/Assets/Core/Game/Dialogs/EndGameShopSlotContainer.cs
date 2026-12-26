// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopSlotContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Kefir.Unity.UIToolkitQuery;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class EndGameShopSlotContainer : Button, IUiToolkitPreviewPlacements
    {
        [Serializable]
        public sealed class UxmlSerializedData : Button.UxmlSerializedData
        {
            [SerializeReference]
            [UxmlObjectReference("preview-rewards")]
            private List<UiToolkitPreviewRewardPlacement.UxmlSerializedData> PreviewRewards;
            [SerializeField]
            private string PreviewRig;
            [SerializeField]
            private string PreviewSettings;
            [SerializeField]
            private bool HideSkinDescription;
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
            private UxmlAttributeFlags PreviewRig_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PreviewSettings_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags HideSkinDescription_UxmlAttributeFlags;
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

            // PORTED_RVA: 0x4d68828
            [Conditional("UNITY_EDITOR")]
            [RegisterUxmlCache]
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new[]
                {
                    new UxmlAttributeNames("PreviewRig", "preview-rig", null, Array.Empty<string>()),
                    new UxmlAttributeNames("PreviewSettings", "preview-settings", null, Array.Empty<string>()),
                    new UxmlAttributeNames("HideSkinDescription", "hide-skin-description", null, Array.Empty<string>()),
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

            // PORTED_RVA: 0x4d69164
            public override object CreateInstance()
            {
                return new EndGameShopSlotContainer();
            }

            // PORTED_RVA: 0x4d691b4
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                EndGameShopSlotContainer container = (EndGameShopSlotContainer)obj;
                if (ShouldWriteAttributeValue(PreviewRig_UxmlAttributeFlags))
                {
                    container.PreviewRig = PreviewRig;
                }
                if (ShouldWriteAttributeValue(PreviewSettings_UxmlAttributeFlags))
                {
                    container.PreviewSettings = PreviewSettings;
                }
                if (ShouldWriteAttributeValue(HideSkinDescription_UxmlAttributeFlags))
                {
                    container.HideSkinDescription = HideSkinDescription;
                }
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

            // PORTED_RVA: 0x4d698c4
            public UxmlSerializedData()
            {
            }
        }

        [Query("egs-card__txt-price")]
        private Label _priceText;
        [Query("egs-card__icon-currency")]
        private VisualElement _priceIcon;
        [Query("egs-card__upgrade-arrows-group")]
        private VisualElement _upgrade;
        [Query("egs-card__icon-lock-check")]
        private VisualElement _lock;
        [Query("egs-card__ribbon-new")]
        private VisualElement _new;
        [Query("egs-card__limit-panel")]
        private VisualElement _limitPanel;
        [Query("egs-card__limit-value")]
        private Label _limitValue;
        [Query("egs-card__timer")]
        private VisualElement _timer;
        [Query("egs-card__timer-text")]
        private Label _timerText;
        [Query("egs-card__title")]
        private LocalizedLabel _title;
        [Query("egs-card__description")]
        private LocalizedLabel _description;
        [Query("egs-card__preview3d")]
        private VisualElement _preview3d;
        [Query("egs-card__reward-preview")]
        private VisualElement _rewardPreview;
        [Query("egs-card__image-root")]
        private VisualElement _previewImageRoot;
        [Query("egs-card__image")]
        private VisualElement _previewImage;
        [Query("egs-card__amount")]
        private Label _previewAmount;
        [Query("egs-card__model-renderer")]
        private VisualElement _previewTexture;
        [Query("egs-card__loading")]
        private VisualElement _previewLoading;

        // PORTED_RVA: 0x4d678ec
        // PORTED_RVA: 0x4d678f4
        [UxmlAttribute]
        public string PreviewRig { get; set; }

        // PORTED_RVA: 0x4d67904
        // PORTED_RVA: 0x4d6790c
        [UxmlAttribute]
        public string PreviewSettings { get; set; }

        // PORTED_RVA: 0x4d6791c
        // PORTED_RVA: 0x4d67924
        [UxmlAttribute]
        public bool HideSkinDescription { get; set; }

        // PORTED_RVA: 0x4d6792c
        // PORTED_RVA: 0x4d67944
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewChar { get; set; }

        // PORTED_RVA: 0x4d6795c
        // PORTED_RVA: 0x4d67974
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewBike { get; set; }

        // PORTED_RVA: 0x4d6798c
        // PORTED_RVA: 0x4d679a4
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewPuppy { get; set; }

        // PORTED_RVA: 0x4d679bc
        // PORTED_RVA: 0x4d679d4
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewFurniture { get; set; }

        // PORTED_RVA: 0x4d679ec
        // PORTED_RVA: 0x4d67a04
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewWeapon { get; set; }

        // PORTED_RVA: 0x4d67a1c
        // PORTED_RVA: 0x4d67a34
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewDogEquipment { get; set; }

        // PORTED_RVA: 0x4d67a4c
        // PORTED_RVA: 0x4d67a64
        [UxmlAttribute]
        public UiToolkitPreviewPlacement PreviewAtv { get; set; }

        // PORTED_RVA: 0x4d67a7c
        // PORTED_RVA: 0x4d67a84
        [UxmlObjectReference("preview-rewards")]
        public List<UiToolkitPreviewRewardPlacement> PreviewRewards { get; set; } = new List<UiToolkitPreviewRewardPlacement>();

        // PORTED_RVA: 0x4d67a94
        public Label PriceText => _priceText ??= this.Q<Label>("egs-card__txt-price");

        // PORTED_RVA: 0x4d67b40
        public VisualElement PriceIcon => _priceIcon ??= this.Q<VisualElement>("egs-card__icon-currency");

        // PORTED_RVA: 0x4d67bec
        public VisualElement Upgrade => _upgrade ??= this.Q<VisualElement>("egs-card__upgrade-arrows-group");

        // PORTED_RVA: 0x4d67c98
        public VisualElement Lock => _lock ??= this.Q<VisualElement>("egs-card__icon-lock-check");

        // PORTED_RVA: 0x4d67d44
        public VisualElement New => _new ??= this.Q<VisualElement>("egs-card__ribbon-new");

        // PORTED_RVA: 0x4d67df0
        public VisualElement LimitPanel => _limitPanel ??= this.Q<VisualElement>("egs-card__limit-panel");

        // PORTED_RVA: 0x4d67e9c
        public Label LimitValue => _limitValue ??= this.Q<Label>("egs-card__limit-value");

        // PORTED_RVA: 0x4d67f48
        public VisualElement Timer => _timer ??= this.Q<VisualElement>("egs-card__timer");

        // PORTED_RVA: 0x4d67ff4
        public Label TimerText => _timerText ??= this.Q<Label>("egs-card__timer-text");

        // PORTED_RVA: 0x4d680a0
        public LocalizedLabel Title => _title ??= this.Q<LocalizedLabel>("egs-card__title");

        // PORTED_RVA: 0x4d6814c
        public LocalizedLabel Description => _description ??= this.Q<LocalizedLabel>("egs-card__description");

        // PORTED_RVA: 0x4d681f8
        public VisualElement Preview3d => _preview3d ??= this.Q<VisualElement>("egs-card__preview3d");

        // PORTED_RVA: 0x4d682a4
        public VisualElement RewardPreview => _rewardPreview ??= this.Q<VisualElement>("egs-card__reward-preview");

        // PORTED_RVA: 0x4d68350
        public VisualElement PreviewImageRoot => _previewImageRoot ??= this.Q<VisualElement>("egs-card__image-root");

        // PORTED_RVA: 0x4d683fc
        public VisualElement PreviewImage => _previewImage ??= this.Q<VisualElement>("egs-card__image");

        // PORTED_RVA: 0x4d684a8
        public Label PreviewAmount => _previewAmount ??= this.Q<Label>("egs-card__amount");

        // PORTED_RVA: 0x4d68554
        public VisualElement PreviewTexture => _previewTexture ??= this.Q<VisualElement>("egs-card__model-renderer");

        // PORTED_RVA: 0x4d68600
        public VisualElement PreviewLoading => _previewLoading ??= this.Q<VisualElement>("egs-card__loading");

        // PORTED_RVA: 0x4d686ac
        public EndGameShopSlotContainer()
        {
        }
    }
}

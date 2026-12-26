// PORTED_CLASS: Assets.Core.Game.Dialogs.NewTrophyRoadDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class NewTrophyRoadDialogContainer : UiToolkitWindowContainer
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            [SerializeField]
            private Sprite PremiumIconSprite;
            [SerializeField]
            private Sprite PremiumTimerIconSprite;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PremiumIconSprite_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags PremiumTimerIconSprite_UxmlAttributeFlags;

            // PORTED_RVA: 0x4da3cd4
            [Conditional("UNITY_EDITOR")]
            [RegisterUxmlCache]
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new[]
                {
                    new UxmlAttributeNames("PremiumIconSprite", "premium-icon-sprite", null),
                    new UxmlAttributeNames("PremiumTimerIconSprite", "premium-timer-icon-sprite", null)
                });
            }

            // PORTED_RVA: 0x4da3f48
            public override object CreateInstance()
            {
                return new NewTrophyRoadDialogContainer();
            }

            // PORTED_RVA: 0x4da3f98
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                NewTrophyRoadDialogContainer target = (NewTrophyRoadDialogContainer)obj;
                if (ShouldWriteAttributeValue(PremiumIconSprite_UxmlAttributeFlags))
                {
                    target.PremiumIconSprite = PremiumIconSprite;
                }

                if (ShouldWriteAttributeValue(PremiumTimerIconSprite_UxmlAttributeFlags))
                {
                    target.PremiumTimerIconSprite = PremiumTimerIconSprite;
                }
            }

            // PORTED_RVA: 0x4da4108
            public UxmlSerializedData()
            {
            }
        }

        [UxmlAttribute]
        public Sprite PremiumIconSprite;
        [UxmlAttribute]
        public Sprite PremiumTimerIconSprite;

        public VisualElement Root { get; private set; }
        public VisualElement Tabs { get; private set; }
        public VisualElement TabNotifications { get; private set; }
        public VisualElement ContentBand { get; private set; }
        public ScrollView ContentViewport { get; private set; }
        public Button CurrentChapterButton { get; private set; }
        public Label CloseLabel { get; private set; }
        public VisualElement StartProgress { get; private set; }
        public VisualElement ChapterProgress { get; private set; }
        public Button ClaimAllButton { get; private set; }
        public Label ClaimAllLabel { get; private set; }
        public Label ClaimAllAmount { get; private set; }
        public Button PremiumButton { get; private set; }
        public VisualElement PremiumIcon { get; private set; }
        public Label PremiumLabel { get; private set; }
        public VisualTreeAsset TabTemplate { get; private set; }
        public VisualTreeAsset ChapterTemplate { get; private set; }
        public VisualTreeAsset QuestTemplate { get; private set; }
        public VisualTreeAsset CellTemplate { get; private set; }
        public VisualTreeAsset TaskTemplate { get; private set; }
        public VisualTreeAsset ChapterProgressTemplate { get; private set; }
        public TrophyRoadCellPartTemplates CellParts { get; private set; }
        public Stack<NewTrophyRoadChapterContainer> ChapterStock { get; }
        public Stack<NewTrophyRoadQuestContainer> QuestStock { get; }
        public Stack<TrophyRoadTabContainer> TabStock { get; }
        public VisualElement ChapterListSpacer { get; }
        public DeferredCall ClaimAllCall { get; private set; }
        public DeferredCall AlignCall { get; private set; }
        public FrameTick WidthTick { get; private set; }
        public FrameTick PrewarmTick { get; private set; }
        public FrameTick ChapterRevealTick { get; private set; }
        public ScrollViewViewport ChapterViewport { get; private set; }
        internal ScrollViewGlide ChapterGlide { get; private set; }

        // PORTED_RVA: 0x4da33f0
        protected override void OnBind()
        {
            Root = this.Q<VisualElement>("trophy-road-dialog") ?? this;
            Tabs = this.Q<VisualElement>("tabs");
            TabNotifications = this.Q<VisualElement>("tab-notifications");
            ContentBand = this.Q<VisualElement>("content-band");
            ContentViewport = this.Q<ScrollView>("content-viewport");
            CurrentChapterButton = this.Q<Button>("current-chapter-button");
            CloseLabel = this.Q<Label>("button-close-label");
            StartProgress = this.Q<VisualElement>("start-progress");
            ChapterProgress = this.Q<VisualElement>("chapter-progress");
            ClaimAllButton = this.Q<Button>("button-claim-all");
            ClaimAllLabel = this.Q<Label>("button-claim-all-label");
            ClaimAllAmount = this.Q<Label>("button-claim-all-amount");
            PremiumButton = this.Q<Button>("button-unlock-premium");
            PremiumIcon = this.Q<VisualElement>("button-unlock-premium-icon");
            PremiumLabel = this.Q<Label>("button-unlock-premium-label");
            TabTemplate = FindTemplate("TrophyRoadTab");
            ChapterTemplate = FindTemplate("NewChapterContainer");
            QuestTemplate = FindTemplate("NewQuestContainer");
            CellTemplate = FindTemplate("TrophyRoadCell");
            TaskTemplate = FindTemplate("NewTaskItem");
            ChapterProgressTemplate = FindTemplate("TrophyRoadChapterProgress");
            CellParts = new TrophyRoadCellPartTemplates(this);
            ClaimAllCall = new DeferredCall(this);
            AlignCall = new DeferredCall(this);
            WidthTick = new FrameTick(this);
            PrewarmTick = new FrameTick(this);
            ChapterRevealTick = new FrameTick(this);
            if (ContentViewport != null)
            {
                ContentViewport.elasticAnimationIntervalMs = 0;
                ContentViewport.AddManipulator(new MouseDragScrollManipulator());
                ChapterGlide = new ScrollViewGlide(ContentViewport, VirtualListAxis.Horizontal);
                ChapterViewport = new ScrollViewViewport(ContentViewport, VirtualListAxis.Horizontal);
            }
        }

        // PORTED_RVA: 0x4da3b6c
        public NewTrophyRoadDialogContainer()
        {
            ChapterStock = new Stack<NewTrophyRoadChapterContainer>();
            QuestStock = new Stack<NewTrophyRoadQuestContainer>();
            TabStock = new Stack<TrophyRoadTabContainer>();
            ChapterListSpacer = new VirtualListSpacer();
        }
    }
}

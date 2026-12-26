// PORTED_CLASS: Assets.Core.Game.Dialogs.NewTrophyRoadChapterContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class NewTrophyRoadChapterContainer : VisualElement
    {
        [Serializable]
        public new sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4d71e94
            public override object CreateInstance()
            {
                return new NewTrophyRoadChapterContainer();
            }

            // PORTED_RVA: 0x4d71ee4
            public UxmlSerializedData()
            {
            }
        }

        public List<TrophyRoadCellContainer> ShowcaseCells { get; }
        public List<VisualElement> StagedParts { get; }
        public VisualElement QuestListSpacer { get; }
        public TrophyRoadChapterClickManipulator ClickManipulator { get; }
        public DeferredCall RefreshCall { get; private set; }
        public DeferredCall QuestLayoutCall { get; private set; }
        public DeferredCall QuestScrollCall { get; private set; }
        public ScrollViewViewport QuestViewport { get; private set; }
        public VisualElement Image { get; private set; }
        public Label Title { get; private set; }
        public Label Description { get; private set; }
        public Label LockTitle { get; private set; }
        public VisualElement QuestPanel { get; private set; }
        public ScrollView QuestList { get; private set; }
        public VisualElement RewardsPanel { get; private set; }
        public VisualElement ProgressBar { get; private set; }
        public VisualElement ShowcaseAnchor { get; private set; }
        public Label RewardsHeader { get; private set; }
        public Label QuestListButtonText { get; private set; }
        public VisualElement ProgressLine { get; private set; }
        public VisualElement ProgressSegments { get; private set; }

        // PORTED_RVA: 0x4d71364
        public void Build(VisualTreeAsset progressTemplate)
        {
            usageHints |= UsageHints.DynamicTransform;
            Image = this.Q<VisualElement>("chapter-image");
            Title = this.Q<Label>("chapter-title");
            Description = this.Q<Label>("chapter-description");
            LockTitle = this.Q<Label>("lock-title");
            QuestPanel = this.Q<VisualElement>("quest-panel");
            QuestList = this.Q<ScrollView>("quest-list");
            RefreshCall = new DeferredCall(this);
            QuestLayoutCall = new DeferredCall(this);
            if (QuestList != null)
            {
                QuestList.contentContainer.usageHints |= UsageHints.GroupTransform;
                QuestList.elasticAnimationIntervalMs = 0;
                QuestScrollCall = new DeferredCall(QuestList);
                QuestViewport = new ScrollViewViewport(QuestList, VirtualListAxis.Vertical);
                QuestList.AddManipulator(new NestedWheelIsolationManipulator());
                QuestList.AddManipulator(new MouseDragScrollManipulator());
            }

            TemplateContainer container = progressTemplate != null ? progressTemplate.Instantiate() : null;
            ProgressBar = container != null && container.childCount > 0 ? container[0] : null;
            ProgressBar?.RemoveFromHierarchy();

            ShowcaseAnchor = this.Q<VisualElement>("btn-bg-arrow");
            RewardsPanel = ShowcaseAnchor != null && ShowcaseAnchor.parent != null
                ? ShowcaseAnchor.parent.Q<VisualElement>("rewards-panel")
                : null;
            RewardsHeader = this.Q<Label>("rewards-header");
            QuestListButtonText = this.Q<Label>("quest-list-button-text");
            ProgressLine = ProgressBar != null ? ProgressBar.Q<VisualElement>("progress-line") : null;
            ProgressSegments = ProgressBar != null ? ProgressBar.Q<VisualElement>("progress-segments") : null;

            VisualElement infoPanel = this.Q<VisualElement>("info-panel");
            if (infoPanel != null)
            {
                foreach (VisualElement child in infoPanel.Children())
                {
                    AddStagedPart(child);
                }
            }

            AddStagedPart(QuestPanel);
            this.AddManipulator(ClickManipulator);
        }

        // PORTED_RVA: 0x4d71c58
        private void AddStagedPart(VisualElement part)
        {
            if (part != null)
            {
                StagedParts.Add(part);
            }
        }

        // PORTED_RVA: 0x4d71d14
        public NewTrophyRoadChapterContainer()
        {
            ShowcaseCells = new List<TrophyRoadCellContainer>();
            StagedParts = new List<VisualElement>();
            QuestListSpacer = new VirtualListSpacer();
            ClickManipulator = new TrophyRoadChapterClickManipulator();
        }
    }
}

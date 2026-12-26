// PORTED_CLASS: Assets.Core.Game.Dialogs.NewTrophyRoadQuestContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class NewTrophyRoadQuestContainer : VisualElement
    {
        [Serializable]
        public new sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4d721c4
            public override object CreateInstance()
            {
                return new NewTrophyRoadQuestContainer();
            }

            // PORTED_RVA: 0x4d72214
            public UxmlSerializedData()
            {
            }
        }

        public Label Title { get; private set; }
        public VisualElement RewardsPanel { get; private set; }
        public VisualElement TaskPanel { get; private set; }
        public List<TrophyRoadCellContainer> RewardCells { get; }
        public List<TrophyRoadTaskContainer> Tasks { get; }
        public DeferredCall RefreshCall { get; private set; }

        // PORTED_RVA: 0x4d71f5c
        public void Build()
        {
            Title = this.Q<Label>("title-text");
            RewardsPanel = this.Q<VisualElement>("rewards-panel");
            TaskPanel = this.Q<VisualElement>("task-panel");
            RefreshCall = new DeferredCall(this);
        }

        // PORTED_RVA: 0x4d720c4
        public NewTrophyRoadQuestContainer()
        {
            RewardCells = new List<TrophyRoadCellContainer>();
            Tasks = new List<TrophyRoadTaskContainer>();
        }
    }
}

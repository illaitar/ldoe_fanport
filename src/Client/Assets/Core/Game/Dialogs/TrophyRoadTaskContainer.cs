// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadTaskContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public sealed class TrophyRoadTaskContainer : VisualElement
    {
        [Serializable]
        public new sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4d728d8
            public override object CreateInstance()
            {
                return new TrophyRoadTaskContainer();
            }

            // PORTED_RVA: 0x4d72928
            public UxmlSerializedData()
            {
            }
        }

        public Label TaskName { get; private set; }
        public Label TaskCounter { get; private set; }

        // PORTED_RVA: 0x4d727a8
        public void Build()
        {
            TaskName = this.Q<Label>("task-name");
            TaskCounter = this.Q<Label>("task-counter");
        }

        // PORTED_RVA: 0x4d72880
        public TrophyRoadTaskContainer()
        {
        }
    }
}

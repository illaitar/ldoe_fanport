// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAnyProgressDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsAnyProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsAnyProgressDescription>
        {
            private readonly IGpgsAchievementProgressTracker[] _trackers;

            // PORTED_RVA: 0x5893584
            public Tracker(GpgsAchievementDescription achievement, GpgsAnyProgressDescription description)
                : base(achievement, description)
            {
                _trackers = new IGpgsAchievementProgressTracker[description.Items.Length];
                for (int i = 0; i < _trackers.Length; i++)
                {
                    _trackers[i] = description.Items[i].CreateTracker(achievement);
                }
            }

            // PORTED_RVA: 0x589373c
            protected override void OnInit()
            {
                for (int i = 0; i < _trackers.Length; i++)
                {
                    _trackers[i].Init(Manager);
                }
            }

            // PORTED_RVA: 0x5893830
            protected override void OnRefresh()
            {
                for (int i = 0; i < _trackers.Length; i++)
                {
                    _trackers[i].Refresh();
                }
            }

            // PORTED_RVA: 0x5893910
            protected override void OnDispose()
            {
                for (int i = 0; i < _trackers.Length; i++)
                {
                    _trackers[i].Dispose();
                }
            }
        }

        // PORTED_RVA: 0x589310c
        public IGpgsAchievementProgressDescription[] Items { get; }

        // PORTED_RVA: 0x5893114
        public GpgsAnyProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IList<object> itemNodes = descrNode.GetObjectList("items", Array.Empty<object>());
            Items = new IGpgsAchievementProgressDescription[itemNodes.Count];
            for (int i = 0; i < itemNodes.Count; i++)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)itemNodes[i];
                Items[i] = FactoryManager.Factory.Build<IGpgsAchievementProgressDescription>(itemNode.GetString("type", ""), itemNode);
            }
        }

        // PORTED_RVA: 0x589351c
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}

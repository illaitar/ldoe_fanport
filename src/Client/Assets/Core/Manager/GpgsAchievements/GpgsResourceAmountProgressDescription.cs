// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsResourceAmountProgressDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsResourceAmountProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsResourceAmountProgressDescription>
        {
            private IResource _resource;

            // PORTED_RVA: 0x589718c
            public Tracker(GpgsAchievementDescription achievement, GpgsResourceAmountProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x58971ec
            protected override void OnInit()
            {
                if (Manager?.Player?.Resources == null)
                {
                    return;
                }
                if (Manager.Player.Resources.TryGetValue(Description.ResourceId, out _resource))
                {
                    _resource.AmountChanged += OnResourceAmountChanged;
                }
            }

            // PORTED_RVA: 0x58973b8
            protected override void OnRefresh()
            {
                if (_resource != null && _resource.GetAmount() >= Description.Minimum)
                {
                    SetProgressAtLeast(1);
                }
            }

            // PORTED_RVA: 0x58974b0
            protected override void OnDispose()
            {
                if (_resource == null)
                {
                    return;
                }
                _resource.AmountChanged -= OnResourceAmountChanged;
                _resource = null;
            }

            // PORTED_RVA: 0x58975c4
            private void OnResourceAmountChanged(IResource resource, double oldValue, double newValue)
            {
                if (newValue >= Description.Minimum)
                {
                    SetProgressAtLeast(1);
                }
            }
        }

        // PORTED_RVA: 0x5897014
        public string ResourceId { get; }

        // PORTED_RVA: 0x589701c
        public int Minimum { get; }

        // PORTED_RVA: 0x5897024
        public GpgsResourceAmountProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ResourceId = descrNode.GetString("resource_id", "");
            Minimum = Math.Max(1, descrNode.GetInt("minimum", 0));
        }

        // PORTED_RVA: 0x5897124
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}

// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsOwnershipProgressDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsOwnershipProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsOwnershipProgressDescription>
        {
            private IBuildingCollection _collection;
            private IResource _resource;
            private bool _droneAttached;

            // PORTED_RVA: 0x5895328
            public Tracker(GpgsAchievementDescription achievement, GpgsOwnershipProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5895388
            protected override void OnInit()
            {
                AttachCollection();
                AttachResource();
                AttachDrone();
            }

            // PORTED_RVA: 0x5895808
            protected override void OnRefresh()
            {
                if (IsOwned())
                {
                    SetProgressAtLeast(1);
                }
            }

            // PORTED_RVA: 0x5895a3c
            protected override void OnDispose()
            {
                if (_collection != null)
                {
                    _collection.Completed -= OnCollectionCompleted;
                }
                if (_resource != null)
                {
                    _resource.AmountChanged -= OnResourceAmountChanged;
                }
                if (_droneAttached && Manager?.Player?.Drone != null)
                {
                    Manager.Player.Drone.Updated -= OnDroneUpdated;
                }
                _collection = null;
                _resource = null;
                _droneAttached = false;
            }

            // PORTED_RVA: 0x58953a8
            private void AttachCollection()
            {
                if (string.IsNullOrEmpty(Description.CollectionId))
                {
                    return;
                }
                _collection = Manager?.Player?.Collections != null
                    ? Manager.Player.Collections.TryGet<IBuildingCollection>(Description.CollectionId)
                    : null;
                if (_collection != null)
                {
                    _collection.Completed += OnCollectionCompleted;
                }
            }

            // PORTED_RVA: 0x5895530
            private void AttachResource()
            {
                if (string.IsNullOrEmpty(Description.ResourceId) || Manager?.Player?.Resources == null)
                {
                    return;
                }
                if (Manager.Player.Resources.TryGetValue(Description.ResourceId, out _resource))
                {
                    _resource.AmountChanged += OnResourceAmountChanged;
                }
            }

            // PORTED_RVA: 0x5895714
            private void AttachDrone()
            {
                if (!Description.CheckDrone || Manager?.Player?.Drone == null)
                {
                    return;
                }
                _droneAttached = true;
                Manager.Player.Drone.Updated += OnDroneUpdated;
            }

            // PORTED_RVA: 0x5895cc8
            private void OnCollectionCompleted(IBuildingCollection collection)
            {
                SetProgressAtLeast(1);
            }

            // PORTED_RVA: 0x5895d14
            private void OnResourceAmountChanged(IResource resource, double oldValue, double newValue)
            {
                if (newValue >= 1.0)
                {
                    SetProgressAtLeast(1);
                }
            }

            // PORTED_RVA: 0x5895d88
            private void OnDroneUpdated()
            {
                if (IsOwned())
                {
                    SetProgressAtLeast(1);
                }
            }

            // PORTED_RVA: 0x589586c
            private bool IsOwned()
            {
                if (_collection != null && _collection.IsCompleted)
                {
                    return true;
                }
                if (_resource != null && _resource.GetAmount() >= 1.0)
                {
                    return true;
                }
                return Description.CheckDrone && Manager?.Player?.Drone?.IsDroneExist() == true;
            }
        }

        // PORTED_RVA: 0x58951a8
        public string CollectionId { get; }

        // PORTED_RVA: 0x58951b0
        public string ResourceId { get; }

        // PORTED_RVA: 0x58951b8
        public bool CheckDrone { get; }

        // PORTED_RVA: 0x58951c0
        public GpgsOwnershipProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            CollectionId = descrNode.GetString("collection_id", "");
            ResourceId = descrNode.GetString("resource_id", "");
            CheckDrone = descrNode.GetBool("check_drone", false);
        }

        // PORTED_RVA: 0x58952c0
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}

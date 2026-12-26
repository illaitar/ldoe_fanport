// PORTED_CLASS: LocalPackages.Producer.Tasks.PointOfInterestTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class PointOfInterestTask : ProducerValueTask<PointOfInterestTaskDescription>
    {
        // PORTED_RVA: 0x47a758c
        private static readonly FlowPort PositionPort = new FlowPort("position");
        private static readonly Func<object, IPointOfInterest> BuildPoint = PointOfInterestTaskDescription.BuildPoint;
        private BoundDataInstanceCache<IPointOfInterest> _pointCache;

        // PORTED_RVA: 0x47a6af4
        public PointOfInterestTask(PointOfInterestTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x47a6b54
        public override bool TryEvaluateValue(FlowPort port, out object value)
        {
            value = null;
            if (!port.Equals(PositionPort))
            {
                return false;
            }

            IPointOfInterest point = GetBoundDataInstance("point", Description.PointRaw, ref _pointCache, BuildPoint, Description.Point);
            if (point == null)
            {
                return false;
            }

            Player player = ResolvePlayer();
            if (player == null)
            {
                return false;
            }

            CharacterModel owner = ResolveOwner();
            if (owner == null)
            {
                return false;
            }

            value = point.Generate(player, Context.Location, owner, Context.Arguments);
            return true;
        }

        // PORTED_RVA: 0x47a6e8c
        private Player ResolvePlayer()
        {
            Player player = Context.EntityContext?.Player;
            if (player != null)
            {
                return player;
            }

            return Context.Entity?.Context?.Player;
        }

        // PORTED_RVA: 0x47a7098
        private CharacterModel ResolveOwner()
        {
            if (Description.Target == PointOfInterestOwner.Tracked)
            {
                return ResolveTrackedOwner();
            }

            return ResolvePlayerOwner();
        }

        // PORTED_RVA: 0x47a7108
        private CharacterModel ResolvePlayerOwner()
        {
            Player player = ResolvePlayer();
            if (player != null && player.Character != null)
            {
                return player.Character;
            }

            return Context.Entity?.TryGet<CharacterModel>("character");
        }

        // PORTED_RVA: 0x47a7274
        private CharacterModel ResolveTrackedOwner()
        {
            LocationModel location = Context.Location;
            if (location == null)
            {
                return null;
            }

            string key = Values.Read("tracking_key", Description.TrackingKey);
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            HashSet<string> ids = Context.EntityTracker?.GetAll(key);
            if (ids == null || ids.Count == 0)
            {
                return null;
            }

            foreach (string uid in ids)
            {
                CharacterModel item = location.Characters.GetItem(uid);
                if (item != null && !item.IsDead)
                {
                    return item;
                }
            }

            return null;
        }
    }
}

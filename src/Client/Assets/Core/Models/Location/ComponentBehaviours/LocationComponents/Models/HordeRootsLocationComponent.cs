// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.HordeRootsLocationComponent
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class HordeRootsLocationComponent : LocationComponentBase<HordeRootsLocationComponentDescription>
    {
        private readonly List<HordeRoot> _allRoots;
        private readonly List<HordeRoot> _roots;

        // PORTED_RVA: 0x5d37390
        public List<HordeRoot> AllRoots => _allRoots;

        // PORTED_RVA: 0x5d37398
        public HordeRootsLocationComponent(HordeRootsLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
            _allRoots = new List<HordeRoot>();
            _roots = new List<HordeRoot>();
            foreach (HordeRootDescription rootDescr in Description.Roots)
            {
                _allRoots.Add(new HordeRoot(rootDescr, description.Points));
            }
        }

        // PORTED_RVA: 0x5d37650
        public Tuple<RootPointDescription, List<HordeRoot>> GetNearestRoots(Vector2 position)
        {
            List<HordeRoot> result = new List<HordeRoot>();
            RootPointDescription nearestPoint = GetNearestPoint(position);
            foreach (HordeRoot root in _roots)
            {
                if (root.HasPoint(nearestPoint))
                {
                    result.Add(root);
                }
            }
            return new Tuple<RootPointDescription, List<HordeRoot>>(nearestPoint, result);
        }

        // PORTED_RVA: 0x5d37a88
        public void ClearRoots()
        {
            _roots.Clear();
        }

        // PORTED_RVA: 0x5d37af8
        public void AddRoot(HordeRoot root)
        {
            _roots.Add(root);
        }

        // PORTED_RVA: 0x5d378dc
        private RootPointDescription GetNearestPoint(Vector2 position)
        {
            float minDistSq = float.PositiveInfinity;
            RootPointDescription nearest = null;
            foreach (RootPointDescription point in Description.Points.Values)
            {
                float dx = position.x - point.Point.x;
                float dy = position.y - point.Point.y;
                float distSq = dx * dx + dy * dy;
                if (distSq < minDistSq)
                {
                    minDistSq = distSq;
                    nearest = point;
                }
            }
            return nearest;
        }

        // PORTED_RVA: 0x5d37ba4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteDictionaryEnd();
        }
    }
}

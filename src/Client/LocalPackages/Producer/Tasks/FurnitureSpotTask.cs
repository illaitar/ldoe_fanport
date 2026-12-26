// PORTED_CLASS: LocalPackages.Producer.Tasks.FurnitureSpotTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public sealed class FurnitureSpotTask : ProducerValueTask<FurnitureSpotTaskDescription>
    {
        private readonly List<FurnitureSpotCandidate> _candidates = new List<FurnitureSpotCandidate>();

        // PORTED_RVA: 0x46262a8
        public FurnitureSpotTask(FurnitureSpotTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x462635c
        public override bool TryEvaluateValue(FlowPort port, out object value)
        {
            value = null;
            bool found = TryFind(out Vector3 spot, out Vector3 center);
            if (port.Equals(FurnitureSpotTaskDescription.FoundPort))
            {
                value = found;
                return true;
            }

            if (port.Equals(FurnitureSpotTaskDescription.SpotPort))
            {
                value = spot;
                return true;
            }

            if (port.Equals(FurnitureSpotTaskDescription.CenterPort))
            {
                value = center;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x4626540
        private bool TryFind(out Vector3 spot, out Vector3 center)
        {
            Vector3 around = Values.Read("around", Description.Around);
            spot = around;
            center = around;

            LocationModel location = Context.Location;
            if (location == null)
            {
                return false;
            }

            float radius = Description.Radius.Read(Values);
            ProducerFurnitureSpots.Collect(location, Description.Furniture, Description.Objects, around, radius, _candidates);
            float offset = Description.Offset.Read(Values);

            foreach (FurnitureSpotCandidate candidate in _candidates)
            {
                if (ProducerFurnitureSpots.TryPickSpot(candidate, around, offset, out Vector3 picked))
                {
                    spot = picked;
                    center = candidate.Center;
                    return true;
                }
            }

            return false;
        }
    }
}

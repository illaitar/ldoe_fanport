// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions.RootPointDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions
{
    public class RootPointDescription
    {
        // PORTED_RVA: 0x5d3e130
        public string Id { get; }

        // PORTED_RVA: 0x5d3e138
        public Vector2 Point { get; }

        // PORTED_RVA: 0x5d3e140
        public float Radius { get; }

        // PORTED_RVA: 0x5d3e06c
        public RootPointDescription(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Point = descrNode.GetVector2("point");
            Radius = descrNode.GetFloat("radius", 0f);
        }
    }
}

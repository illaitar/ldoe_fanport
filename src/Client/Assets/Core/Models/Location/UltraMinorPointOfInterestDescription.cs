// PORTED_CLASS: Assets.Core.Models.Location.UltraMinorPointOfInterestDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class UltraMinorPointOfInterestDescription : global::Assets.Core.Models.Description.Description
    {
        public readonly struct Rect
        {
            public readonly Vector3 Origin;
            public readonly float Width;
            public readonly float Height;

            // PORTED_RVA: 0x5d135bc
            public Rect(IDictionary<string, object> descrNode)
            {
                Origin = descrNode.GetVector3("origin");
                Width = descrNode.GetFloat("width", 10f);
                Height = descrNode.GetFloat("height", 20f);
            }
        }

        // PORTED_RVA: 0x5d135a8
        public Rect BoundingRect { get; }

        // PORTED_RVA: 0x5d13508
        public UltraMinorPointOfInterestDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BoundingRect = new Rect(descrNode.GetNode("bounding_rect"));
        }
    }
}

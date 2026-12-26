// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.OffsetDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class OffsetDescription
    {
        // PORTED_RVA: 0x466bfa0
        public Vector3 Position { get; }

        // PORTED_RVA: 0x466bfac
        public Vector3 Rotation { get; }

        // PORTED_RVA: 0x466bfb8
        public Vector3 Scale { get; }

        // PORTED_RVA: 0x466bfc4
        public OffsetDescription(IDictionary<string, object> descrNode)
        {
            Position = descrNode.GetVector3("position", Vector3.zero);
            Rotation = descrNode.GetVector3("rotation", Vector3.zero);
            Scale = descrNode.GetVector3("scale", Vector3.one);
        }
    }
}

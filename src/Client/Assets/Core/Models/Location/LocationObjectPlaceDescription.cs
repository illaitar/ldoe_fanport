// PORTED_CLASS: Assets.Core.Models.Location.LocationObjectPlaceDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public class LocationObjectPlaceDescription
    {
        // PORTED_RVA: 0x5cfbf28
        public Vector3 Place { get; }
        // PORTED_RVA: 0x5cfbf34
        public float Height { get; }
        // PORTED_RVA: 0x5cfbf3c
        public string LocationBlackboardKey { get; }
        // PORTED_RVA: 0x5cfbf44
        public string Roof { get; }

        // PORTED_RVA: 0x5cfbf4c
        public LocationObjectPlaceDescription(IDictionary<string, object> descrNode)
        {
            Place = descrNode.GetVector3("place", Vector3.zero);
            Height = descrNode.GetFloat("height", 0f);
            LocationBlackboardKey = descrNode.GetString("location_blackboard_key", string.Empty);
            Roof = descrNode.GetString("roof", string.Empty);
        }
    }
}

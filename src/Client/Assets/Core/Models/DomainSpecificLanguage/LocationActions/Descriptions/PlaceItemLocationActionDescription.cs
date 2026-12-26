// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlaceItemLocationActionDescription
using Extensions;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PlaceItemLocationActionDescription : DelayLocationActionDescription
    {
        public string CompleteAction
        {
            // PORTED_RVA: 0x45e0994
            get;
        }

        public Vector3 PlaceOffset
        {
            // PORTED_RVA: 0x45e099c
            get;
        }

        // PORTED_RVA: 0x45e09a8
        public PlaceItemLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CompleteAction = descrNode.GetString("complete_action", string.Empty);
            List<float> offset = descrNode.GetFloatList("place_offset");
            PlaceOffset = new Vector3(offset[0], offset[1], offset[2]);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.SimpleLocationBehaviourDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class SimpleLocationBehaviourDescription : LocationBehaviourDescriptionBase
    {
        // PORTED_RVA: 0x5d492e0
        public string ComponentId { get; }

        // PORTED_RVA: 0x5d492e8
        public SimpleLocationBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ComponentId = descrNode.GetString("cid", string.Empty);
        }

        // PORTED_RVA: 0x5d49388
        public override IEnumerable<string> GetComponentIds()
        {
            yield return ComponentId;
        }

        // PORTED_RVA: 0x5d4943c
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d49488
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield break;
        }
    }
}

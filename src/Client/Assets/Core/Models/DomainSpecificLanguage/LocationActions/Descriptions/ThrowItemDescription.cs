// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ThrowItemDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ThrowItemDescription
    {
        public IPointOfInterest TargetPoint
        {
            // PORTED_RVA: 0x45e5f1c
            get;
        }

        public string LocationObjectForThrowId
        {
            // PORTED_RVA: 0x45e5f24
            get;
        }

        public string PoolItemId
        {
            // PORTED_RVA: 0x45e5f2c
            get;
        }

        // PORTED_RVA: 0x45e5f34
        public ThrowItemDescription(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("target_point");
            TargetPoint = FactoryManager.Factory.Build<IPointOfInterest>(node.GetString("type"), node);
            LocationObjectForThrowId = descrNode.GetString("location_object_for_throw_id");
            PoolItemId = descrNode.GetString("pool_item_id");
        }
    }
}

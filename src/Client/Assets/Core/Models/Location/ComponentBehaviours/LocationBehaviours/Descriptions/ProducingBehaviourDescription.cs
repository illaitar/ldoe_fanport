// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.ProducingBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class ProducingBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _producingDynamicComponentId;
        private readonly double _producePeriod;
        private readonly float _producePower;

        // PORTED_RVA: 0x5d45e44
        public ProducingBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _producingDynamicComponentId = descrNode.GetString("dcid_producing", string.Empty);
            _producePeriod = descrNode.GetDouble("produce_period", 0.0);
            _producePower = descrNode.GetFloat("produce_power", 0f);
        }

        // PORTED_RVA: 0x5d45f48
        public override IEnumerable<string> GetComponentIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d45fe8
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            yield return new Tuple<string, string>(_producingDynamicComponentId, _producingDynamicComponentId + uid);
        }

        // PORTED_RVA: 0x5d460b8
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d46158
        public ProducingLocationComponent GetProducingLocationComponent(LocationModel location, string workerUid)
        {
            return location.LocationComponents.GetLocationComponent<ProducingLocationComponent>(_producingDynamicComponentId + workerUid);
        }

        // PORTED_RVA: 0x5d461d4
        public bool Check(double time)
        {
            return time >= _producePeriod;
        }

        // PORTED_RVA: 0x5d461e4
        public void Produce(ProducingLocationComponent producingComponent)
        {
            producingComponent.ChangeProduced(_producePower);
        }
    }
}

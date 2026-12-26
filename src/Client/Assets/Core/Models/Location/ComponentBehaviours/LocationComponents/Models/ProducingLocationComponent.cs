// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.ProducingLocationComponent
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class ProducingLocationComponent : JobLocationComponentBase<SimpleLocationComponentDescription>
    {
        private float _produced;

        // PORTED_RVA: 0x5d38928
        // PORTED_RVA: 0x5d389c4
        public event Action Changed;

        // PORTED_RVA: 0x5d38a60
        public ProducingLocationComponent(SimpleLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
            _produced = initNode.GetFloat("produced", 0f);
        }

        // PORTED_RVA: 0x5d38b00
        public void ChangeProduced(float amount)
        {
            _produced += amount;
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5d38b28
        protected override void OnSerialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("produced", _produced);
        }
    }
}

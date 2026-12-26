// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions.BoolStateLocationComponentViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions
{
    public class BoolStateLocationComponentViewDescription : LocationComponentViewDescriptionBase
    {
        // PORTED_RVA: 0x5d2f254
        public Dictionary<string, bool> States { get; }

        // PORTED_RVA: 0x5d2f25c
        public BoolStateLocationComponentViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> statesNode = descrNode.GetNode("states");
            States = new Dictionary<string, bool>();
            foreach (string key in statesNode.Keys)
            {
                States[key] = statesNode.GetBool(key, false);
            }
        }
    }
}

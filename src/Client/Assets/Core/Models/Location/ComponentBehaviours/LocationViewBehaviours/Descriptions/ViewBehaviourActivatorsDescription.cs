// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.ViewBehaviourActivatorsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public class ViewBehaviourActivatorsDescription : LocationBehaviourViewDescriptionBase
    {
        private readonly string _statesComponentId;

        // PORTED_RVA: 0x5d2415c
        public Dictionary<string, List<string>> BehaviourGroups { get; }

        // PORTED_RVA: 0x5d24164
        public List<string> Behaviours { get; }

        // PORTED_RVA: 0x5d2416c
        public ViewBehaviourActivatorsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _statesComponentId = descrNode.GetString("states_component_id", string.Empty);
            BehaviourGroups = new Dictionary<string, List<string>>();
            IDictionary<string, object> behavioursNode = descrNode.GetNode("behaviours");
            Behaviours = new List<string>(behavioursNode.Keys);
            foreach (string key in behavioursNode.Keys)
            {
                string groupName = behavioursNode.GetString(key, string.Empty);
                if (!BehaviourGroups.TryGetValue(groupName, out List<string> group))
                {
                    group = new List<string>();
                    BehaviourGroups[groupName] = group;
                }
                group.Add(key);
            }
        }

        // PORTED_RVA: 0x5d24778
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _statesComponentId;
        }
    }
}

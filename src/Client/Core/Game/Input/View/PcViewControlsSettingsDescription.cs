using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Core.Game.Input.View
{
    public class PcViewControlsSettingsDescription : Description
    {
        public Dictionary<string, ControlsGroupViewDescription> ControlsGroupsViewDescriptions { get; }

        public PcViewControlsSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> groupsNode = descrNode.GetNode("controls_groups");
            ControlsGroupsViewDescriptions = new Dictionary<string, ControlsGroupViewDescription>(groupsNode.Count);
            foreach (string key in groupsNode.Keys)
            {
                IDictionary<string, object> groupNode = groupsNode.GetNode(key);
                ControlsGroupsViewDescriptions[key] = new ControlsGroupViewDescription(key, groupNode);
            }
        }
    }
}

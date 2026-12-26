// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapViewDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4846a94
        public global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventViewDescription> Events { get; }

        // PORTED_RVA: 0x4846a9c
        public global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewDescription> Locations { get; }

        // PORTED_RVA: 0x4846aa4
        public global::System.Collections.Generic.IList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapSiegeViewDescription> Sieges { get; }

        // PORTED_RVA: 0x4846aac
        public GlobalMapViewDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Events = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventViewDescription>();
            global::System.Collections.Generic.IDictionary<string, object> eventsNode = descrNode.GetNode("events");
            foreach (string key in eventsNode.Keys)
            {
                Events.Add(key, new global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventViewDescription(key, eventsNode.GetNode(key)));
            }
            Locations = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewDescription>();
            global::System.Collections.Generic.IDictionary<string, object> locationsNode = descrNode.GetNode("locations");
            foreach (string key in locationsNode.Keys)
            {
                Locations.Add(key, new global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationViewDescription(key, locationsNode.GetNode(key)));
            }
            Sieges = new global::System.Collections.Generic.List<global::Assets.Core.Game.GlobalMap.Models.GlobalMapSiegeViewDescription>();
            foreach (global::System.Collections.Generic.IDictionary<string, object> node in descrNode.GetNodeList("sieges"))
            {
                Sieges.Add(new global::Assets.Core.Game.GlobalMap.Models.GlobalMapSiegeViewDescription(node));
            }
        }
    }
}

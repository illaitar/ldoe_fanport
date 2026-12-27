// PORTED_CLASS: Assets.Core.Models.LiveOpsEvent.LiveOpsEventModelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Resources.Description;
using Client.Models.Users.EventModel;
using Extensions;

namespace Assets.Core.Models.LiveOpsEvent
{
    public sealed class LiveOpsEventModelDescription : EventModelDescription
    {
        public HashSet<string> Quests { get; }
        public HashSet<string> GlobalMapEvents { get; }
        public Descriptions<IResourceDescription> Resources { get; }

        public LiveOpsEventModelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Quests = descrNode != null ? descrNode.GetHashSetString("quests") : new HashSet<string>();
            GlobalMapEvents = descrNode != null ? descrNode.GetHashSetString("global_map_events") : new HashSet<string>();
            IDictionary<string, object> resNode = descrNode != null ? descrNode.TryGetNode("resources") : null;
            Resources = resNode != null && resNode.Count > 0
                ? CreateTypedDescriptions<IResourceDescription>(resNode)
                : new Descriptions<IResourceDescription>();
        }

        // PORTED_RVA: 0x5d52890
        public override IEventModel CreateModel(EventModelContext context, IDictionary<string, object> initNode)
        {
            return new LiveOpsEventModel(context, initNode, this);
        }
    }
}

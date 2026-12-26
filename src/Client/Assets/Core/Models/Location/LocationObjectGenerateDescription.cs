// PORTED_CLASS: Assets.Core.Models.Location.LocationObjectGenerateDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class LocationObjectGenerateDescription : SimpleObjectGenerateDescription
    {
        // PORTED_RVA: 0x5cfbf18
        public IReward Reward { get; }
        // PORTED_RVA: 0x5cfbf20
        public Dictionary<string, Vector3> ClearSlots { get; }

        // PORTED_RVA: 0x5cf9e40
        public LocationObjectGenerateDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            ClearSlots = descrNode.GetDictionaryStringVector3("clear_slots");
        }
    }
}

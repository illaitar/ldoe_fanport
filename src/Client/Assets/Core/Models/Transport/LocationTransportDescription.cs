// PORTED_CLASS: Assets.Core.Models.Transport.LocationTransportDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Transport
{
    public class LocationTransportDescription : Description.Description
    {
        // PORTED_RVA: 0x5b84534
        public Vector3 Position { get; }

        // PORTED_RVA: 0x5b84540
        public float Rotation { get; }

        // PORTED_RVA: 0x5b84548
        public string Transport { get; }

        // PORTED_RVA: 0x5b84550
        public string TriggerId { get; }

        // PORTED_RVA: 0x5b84558
        public IDictionary<string, object> Data { get; }

        // PORTED_RVA: 0x5b84560
        public IReward SpawnReward { get; }

        // PORTED_RVA: 0x5b84568
        public IRequirement SpawnRequirement { get; }

        // PORTED_RVA: 0x5b84570
        public string CreateReward { get; }

        // PORTED_RVA: 0x5b84578
        public LocationTransportDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Position = descrNode.GetVector3("position");
            Rotation = descrNode.GetFloat("rotation", 0f);
            Transport = descrNode.GetString("transport", string.Empty);
            TriggerId = descrNode.GetString("trigger_id", string.Empty);
            Data = RawNodeDetacher.DetachRawNode(descrNode.GetNode("data"));
            CreateReward = descrNode.GetString("create_reward", string.Empty);
            SpawnReward = BuildTypedDescription<IReward>(descrNode.GetNode("spawn_reward"));
            SpawnRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("spawn_requirement"));
        }
    }
}

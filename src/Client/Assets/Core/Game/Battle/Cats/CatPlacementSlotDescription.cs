// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatPlacementSlotDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using UnityEngine;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatPlacementSlotDescription : Description
    {
        // PORTED_RVA: 0x4be8d00
        public IPointOfInterest PlacementPoint { get; }

        // PORTED_RVA: 0x4be8d08
        public Vector3 Rotation { get; }

        // PORTED_RVA: 0x4be8d14
        public List<string> BlockSlots { get; }

        // PORTED_RVA: 0x4be8d1c
        public List<string> IdleGroups { get; }

        // PORTED_RVA: 0x4be8d24
        public List<string> ExcludeTriggers { get; }

        // PORTED_RVA: 0x4be8b44
        public CatPlacementSlotDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PlacementPoint = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("placement"));
            Rotation = descrNode.GetVector3("rotation");
            BlockSlots = descrNode.GetStringList("block_slots");
            IdleGroups = descrNode.GetStringList("idle_groups");
            ExcludeTriggers = descrNode.GetStringList("exclude_triggers");
        }
    }
}

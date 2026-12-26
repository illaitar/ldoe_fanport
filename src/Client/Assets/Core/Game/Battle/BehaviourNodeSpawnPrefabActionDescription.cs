// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeSpawnPrefabActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeSpawnPrefabActionDescription : BehaviourNodeActionDescription
    {
        // PORTED_RVA: 0x4a447b0
        public string PrefabAddressable { get; set; }

        // PORTED_RVA: 0x4a447c0
        public Vector3 Position { get; set; }

        // PORTED_RVA: 0x4a447d8
        public Vector3 Rotation { get; set; }

        // PORTED_RVA: 0x4a447f0
        public BehaviourNodeSpawnPrefabActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            PrefabAddressable = descrNode.GetString("prefab_addressable", "");
            Position = descrNode.GetVector3("position");
            Rotation = descrNode.GetVector3("rotation");
        }

        // PORTED_RVA: 0x4a448f8
        public override bool Do(Player player)
        {
            player.Context.ModelView.SpawnPrefabHighlightTipModelView.HighlightTip(this);
            return true;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Extensions;

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly float _breakFakeRandom;
        private readonly float _turretVictoryChance;
        private readonly string _inventoryId;
        private readonly global::System.Collections.Generic.IDictionary<string, float> _costModifiers;
        private readonly global::Assets.Core.Models.LocationEventAction.ILocationEventActionDescription _spawnAction;
        private readonly global::System.Collections.Generic.HashSet<string> _avoidsToKill;
        private readonly global::System.Collections.Generic.HashSet<string> _lootTags;
        private readonly global::System.Collections.Generic.HashSet<string> _avoidStacksToLoot;
        private readonly global::Assets.Core.Models.LocationEventAction.ILocationEventActionDescription _spawnKilledByTurretAction;
        private readonly global::Assets.Core.Models.Builder.RaidGraph.RaidPowerDescription _power;

        public global::Assets.Core.Models.Builder.RaidGraph.RaidPowerDescription Power
        {
            // PORTED_RVA: 0x5ed3968
            get => _power;
        }

        public string InventoryId
        {
            // PORTED_RVA: 0x5ed3970
            get => _inventoryId;
        }

        public float BreakFakeRandom
        {
            // PORTED_RVA: 0x5ed3978
            get => _breakFakeRandom;
        }

        public float TurretVictoryChance
        {
            // PORTED_RVA: 0x5ed3980
            get => _turretVictoryChance;
        }

        public global::Assets.Core.Models.LocationEventAction.ILocationEventActionDescription SpawnAction
        {
            // PORTED_RVA: 0x5ed3988
            get => _spawnAction;
        }

        public global::Assets.Core.Models.LocationEventAction.ILocationEventActionDescription SpawnKilledByTurretAction
        {
            // PORTED_RVA: 0x5ed3990
            get => _spawnKilledByTurretAction;
        }

        public global::System.Collections.Generic.HashSet<string> AvoidsToKill
        {
            // PORTED_RVA: 0x5ed3998
            get => _avoidsToKill;
        }

        public global::System.Collections.Generic.HashSet<string> LootTags
        {
            // PORTED_RVA: 0x5ed39a0
            get => _lootTags;
        }

        // PORTED_RVA: 0x5ed322c
        public RaidDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _breakFakeRandom = descrNode.GetFloat("break_fake_random");
            _turretVictoryChance = descrNode.GetFloat("turret_victory_chance");
            _inventoryId = descrNode.GetString("inventory_id", string.Empty);
            _avoidsToKill = descrNode.GetHashSetString("avoids_to_kill");
            _lootTags = descrNode.GetHashSetString("loot_tags");
            _avoidStacksToLoot = descrNode.GetHashSetString("avoids_to_loot", GetDefaultAvoidsToLoot());
            _power = BuildTypedDescription<global::Assets.Core.Models.Builder.RaidGraph.RaidPowerDescription>(descrNode.GetNode("power"));
            _spawnAction = BuildTypedDescription<global::Assets.Core.Models.LocationEventAction.ILocationEventActionDescription>(descrNode.TryGetNode("spawn_action"));
            _spawnKilledByTurretAction = BuildTypedDescription<global::Assets.Core.Models.LocationEventAction.ILocationEventActionDescription>(descrNode.TryGetNode("spawn_killed_by_turret_raid_avatar"));
            _costModifiers = new global::System.Collections.Generic.Dictionary<string, float>();
            foreach (var kvp in descrNode.TryGetNode("cost_modifiers"))
            {
                _costModifiers[kvp.Key] = Convert.ToSingle(kvp.Value);
            }
        }

        // PORTED_RVA: 0x5ed3870
        private global::System.Collections.Generic.HashSet<string> GetDefaultAvoidsToLoot()
        {
            return new global::System.Collections.Generic.HashSet<string>
            {
                "drag_box",
                "engine_good_portable",
                "engine_bad_portable"
            };
        }

        // PORTED_RVA: 0x5ed30b8
        public float GetModifier(string inventoryStackId)
        {
            return _costModifiers.TryGetValue(inventoryStackId, out float value) ? value : 1f;
        }

        // PORTED_RVA: 0x5ed2378
        public bool CheckAllowToLoot(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (stack == null)
            {
                return false;
            }
            return !_avoidStacksToLoot.Contains(stack.GetDescription().Id);
        }
    }
}

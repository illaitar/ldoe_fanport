// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public readonly struct WeaponGenerationData : global::System.IEquatable<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData>
    {
        private static readonly global::System.Collections.Generic.IReadOnlyDictionary<string, string> EmptyModules;
        public readonly string WeaponId;
        public readonly global::System.Collections.Generic.IReadOnlyDictionary<string, string> Modules;
        public readonly string MaterialId;

        // PORTED_RVA: 0x4ab6764
        static WeaponGenerationData()
        {
            EmptyModules = new global::System.Collections.Generic.Dictionary<string, string>();
        }

        // PORTED_RVA: 0x4aaf7dc
        public WeaponGenerationData(string weaponId, global::System.Collections.Generic.Dictionary<string, string> modules, string materialId = "")
        {
            WeaponId = weaponId;
            Modules = CopyModules(modules);
            MaterialId = materialId;
        }

        // PORTED_RVA: 0x4ab570c
        public WeaponGenerationData(global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack stack, string materialId = "")
        {
            var weaponItem = global::Client.Models.References.References.Instance.Items.Get<global::Assets.Core.Models.Items.WeaponItemDescription>(stack.Id);
            WeaponId = global::Client.Models.References.References.Instance.WeaponViews[weaponItem.WeaponId].PoolId;
            var modules = new global::System.Collections.Generic.Dictionary<string, string>();
            foreach (var slot in stack.Slots)
            {
                modules[slot.Key] = slot.Value.CurrentModule.Id;
            }

            Modules = modules;
            MaterialId = materialId;
        }

        // PORTED_RVA: 0x4ab5b6c
        public WeaponGenerationData(global::Assets.Core.Models.Characters.CharacterModel character, global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack stack, string materialId = "")
        {
            var references = character.Context.References;
            var weaponItem = references.Items.Get<global::Assets.Core.Models.Items.WeaponItemDescription>(stack.Id);
            var weaponDescription = weaponItem.GetWeaponDescription(character, character.Context.Arguments);
            WeaponId = references.WeaponViews[weaponDescription.Id].PoolId;
            var modules = new global::System.Collections.Generic.Dictionary<string, string>();
            foreach (var slot in stack.Slots)
            {
                modules[slot.Key] = slot.Value.CurrentModule.Id;
            }

            Modules = modules;
            MaterialId = materialId;
        }

        // PORTED_RVA: 0x4aae95c
        public bool Equals(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData other)
        {
            if (!string.Equals(WeaponId, other.WeaponId, global::System.StringComparison.Ordinal))
            {
                return false;
            }

            var leftModules = Modules ?? EmptyModules;
            var rightModules = other.Modules ?? EmptyModules;
            if (leftModules.Count != rightModules.Count)
            {
                return false;
            }

            foreach (var pair in leftModules)
            {
                if (!rightModules.TryGetValue(pair.Key, out string otherValue) || !string.Equals(pair.Value, otherValue, global::System.StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4ab5fb0
        public override int GetHashCode()
        {
            var hashCode = new global::System.HashCode();
            hashCode.Add(WeaponId ?? string.Empty);
            hashCode.Add(CombineModules(Modules ?? EmptyModules));
            return hashCode.ToHashCode();
        }

        // PORTED_RVA: 0x4ab66c0
        public override bool Equals(object obj)
        {
            return obj is global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData other && Equals(other);
        }

        // PORTED_RVA: 0x4ab53ec
        private static global::System.Collections.Generic.IReadOnlyDictionary<string, string> CopyModules(global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, string>> modules)
        {
            var result = new global::System.Collections.Generic.Dictionary<string, string>();
            if (modules == null)
            {
                return result;
            }

            foreach (var pair in modules)
            {
                result[pair.Key] = pair.Value;
            }

            return result;
        }

        // PORTED_RVA: 0x4ab60ec
        private static int CombineModules(global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, string>> modules)
        {
            var list = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, string>>();
            foreach (var pair in modules)
            {
                list.Add(pair);
            }

            list.Sort((left, right) => string.CompareOrdinal(left.Key, right.Key));
            var hashCode = new global::System.HashCode();
            foreach (var pair in list)
            {
                hashCode.Add(pair.Key ?? string.Empty);
                hashCode.Add(pair.Value ?? string.Empty);
            }

            return hashCode.ToHashCode();
        }
    }
}

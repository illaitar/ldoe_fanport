// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Items;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.WeaponModules;
using Assets.Core.Models.WeaponSlots;
using Assets.Core.Models.WeaponStats;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Utils;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class WeaponInventoryStack : BaseDurabilityInventoryStack<WeaponInventoryStackDescription>
    {
        public const string ModuleIndexesCodes = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private readonly IDictionary<string, WeaponSlot> _slots = new Dictionary<string, WeaponSlot>();
        private readonly IDictionary<string, float> _stats = new Dictionary<string, float>();
        private readonly char[] _slotsCodes;

        // PORTED_RVA: 0x5da33c8
        // PORTED_RVA: 0x5da3464
        public event WeaponInventoryStackHandler SlotsChanged;

        // PORTED_RVA: 0x5da3500
        public IEnumerable<KeyValuePair<string, WeaponSlot>> Slots => _slots;

        // PORTED_RVA: 0x5da3508
        // PORTED_RVA: 0x5da3510
        public int ModifiedSlotsCount { get; private set; }

        // PORTED_RVA: 0x5da2dc0
        public WeaponInventoryStack(string id, WeaponInventoryStackDescription description, IDictionary<string, object> initNode)
            : this(id, description, initNode, References.Instance)
        {
        }

        // PORTED_RVA: 0x5da3518
        public WeaponInventoryStack(string id, WeaponInventoryStackDescription description, IDictionary<string, object> initNode, IClientReferences references)
            : base(id, description, initNode, references)
        {
            IDictionary<string, WeaponSlotDescription> weaponSlots = references.WeaponSlots;
            _slotsCodes = new char[Description.Slots.Count + 2];
            string slotsStr = initNode.GetString("slots", string.Empty);
            for (int i = 0; i < description.Slots.Count; i++)
            {
                int moduleIndex = i < slotsStr.Length ? ModuleIndexesCodes.IndexOf(slotsStr[i]) : -1;
                string slotId = description.Slots[i];
                _slots.Add(slotId, new WeaponSlot(weaponSlots[slotId], moduleIndex));
            }
            UpdateModulesBoosts();
            UpdateModifiedSlotsCount();
            int maxDurability = GetMaximumDurability();
            int durability = initNode.GetInt("durability", maxDurability);
            SetDurability(Math.Min(durability, maxDurability));
        }

        // PORTED_RVA: 0x5da40e4
        private void UpdateModifiedSlotsCount()
        {
            ModifiedSlotsCount = 0;
            foreach (WeaponSlot slot in _slots.Values)
            {
                if (slot.IsModified)
                {
                    ModifiedSlotsCount++;
                }
            }
        }

        // PORTED_RVA: 0x5da39b4
        private void UpdateModulesBoosts()
        {
            var weaponStats = _references.WeaponStats;
            foreach (KeyValuePair<string, WeaponStatDescription> stat in weaponStats)
            {
                _stats[stat.Key] = 0f;
            }
            double durabilityBoost = 0.0;
            foreach (KeyValuePair<string, WeaponSlot> pair in _slots)
            {
                WeaponModuleDescription module = pair.Value.CurrentModule;
                foreach (KeyValuePair<string, WeaponStatDescription> stat in weaponStats)
                {
                    _stats[stat.Key] += module.GetStat(stat.Key);
                }
                durabilityBoost += module.Durability;
            }
            BoostMaxDurability((int)(durabilityBoost * Description.MaxDurability));
        }

        // PORTED_RVA: 0x5da441c
        public bool CheckSetModule(IEntity player, string slotId, string moduleId)
        {
            WeaponModuleDescription module = player.Context.References.WeaponModules[moduleId];
            if (!_slots[slotId].Description.Modules.Contains(moduleId))
            {
                return false;
            }
            return module.Requirement.Check(player);
        }

        // PORTED_RVA: 0x5da469c
        public static bool IsNewModule(string moduleId)
        {
            if (moduleId.Contains("_default"))
            {
                return false;
            }
            return !LdoePlayerPrefs.HasKey("module_" + moduleId);
        }

        // PORTED_RVA: 0x5da4764
        public void SetModule(string slotId, string moduleId)
        {
            InnerSetModule(slotId, moduleId);
            UpdateChanged();
        }

        // PORTED_RVA: 0x5da4a50
        public async IAwaiter<SetModulesResult> TrySetModules(IEntity player, IDictionary<string, string> slots)
        {
            IEither<IValue, IValue> result = await Description.ServerAdapter.SetModules((Player)player, slots);
            if (result.IsLeft)
            {
                return default;
            }
            List<string> oldModules = _slots.Values.Select(slot => slot.CurrentModule.Id).ToList();
            List<string> newModules = new List<string>();
            foreach (KeyValuePair<string, string> pair in slots)
            {
                if (CheckSetModule(player, pair.Key, pair.Value))
                {
                    InnerSetModule(pair.Key, pair.Value);
                    newModules.Add(pair.Value);
                }
            }
            UpdateChanged();
            return new SetModulesResult(true, oldModules, newModules);
        }

        // PORTED_RVA: 0x5da4b4c
        public void SetModules(IDictionary<string, string> slots)
        {
            foreach (KeyValuePair<string, string> pair in slots)
            {
                InnerSetModule(pair.Key, pair.Value);
            }
            UpdateChanged();
        }

        // PORTED_RVA: 0x5da4e18
        public void SetModules(IEnumerable<KeyValuePair<string, WeaponSlot>> slots)
        {
            foreach (KeyValuePair<string, WeaponSlot> pair in slots)
            {
                InnerSetModule(pair.Key, pair.Value.CurrentModule.Id);
            }
            UpdateChanged();
        }

        // PORTED_RVA: 0x5da48f8
        private void UpdateChanged()
        {
            int oldDurability = Durability;
            int oldMaxDurability = GetMaximumDurability();
            bool brokeable = DurabilityStackDescription.Brokeable;
            UpdateModulesBoosts();
            int newMaxDurability = GetMaximumDurability();
            int scaledDurability = (int)((double)oldDurability / (double)oldMaxDurability * (double)newMaxDurability);
            int minDurability = brokeable ? 1 : 0;
            SetDurability(scaledDurability <= minDurability ? minDurability : scaledDurability);
            UpdateModifiedSlotsCount();
            CallSlotsChanged();
            CallChanged();
        }

        // PORTED_RVA: 0x5da477c
        private void InnerSetModule(string slotId, string moduleId)
        {
            WeaponModuleDescription module = _references.WeaponModules[moduleId];
            if (_slots.TryGetValue(slotId, out WeaponSlot slot))
            {
                slot.SetModule(module);
            }
        }

        // PORTED_RVA: 0x5da5128
        public void Equip(IEntity character)
        {
            IResourceCollection stats = character.Get<IResourceCollection>("stats");
            foreach ((string statId, DynamicResourceModifier modifier) in GetCharacterWeaponStatModifiers(character.Context.Player, character.Context.References))
            {
                ((DynamicResource)stats[statId]).AddModifier(modifier);
            }
        }

        // PORTED_RVA: 0x5da56fc
        public void UnEquip(IEntity character)
        {
            IResourceCollection stats = character.Get<IResourceCollection>("stats");
            foreach ((string statId, DynamicResourceModifier modifier) in GetCharacterWeaponStatModifiers(character.Context.Player, character.Context.References))
            {
                ((DynamicResource)stats[statId]).RemoveModifier(modifier);
            }
        }

        // PORTED_RVA: 0x5da564c
        public IEnumerable<(string, DynamicResourceModifier)> GetCharacterWeaponStatModifiers(Player player, References references)
        {
            var weaponStats = references.WeaponStats;
            var weaponStatAmounts = references.WeaponStatAmounts;
            WeaponItemDescription weaponItem = references.Items.Get<WeaponItemDescription>(Description.Id);
            WeaponDescription weaponDescription = references.Weapons[weaponItem.WeaponId];
            foreach (WeaponStatDescription statDescription in weaponStats.Values)
            {
                if (statDescription is CharacterModifyWeaponStatDescription modifyStat)
                {
                    float amount = weaponStatAmounts[modifyStat.Id].Generate(player, weaponDescription, this);
                    yield return (modifyStat.Stat, new DynamicResourceModifier(DynamicResourceModifier.Type.Additive, amount));
                }
            }
        }

        // PORTED_RVA: 0x5da5c54
        public float GetBoost(string statId)
        {
            return _stats.TryGetValue(statId, out float value) ? value : 0f;
        }

        // PORTED_RVA: 0x5da5d24
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            IDictionary<string, object> node = base.GetCloneRawNode();
            char[] encoded = GetEncodedSlots();
            node["slots"] = new string(encoded, 1, Description.Slots.Count);
            return node;
        }

        // PORTED_RVA: 0x5da6008
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            base.OnSerialize(writer, nextValue);
            writer.NextValue();
            writer.WriteKeyValue("slots", GetEncodedSlots());
            OnWeaponSerialize(writer);
        }

        // PORTED_RVA: 0x5da6180
        protected virtual void OnWeaponSerialize(ISerializeWriter writer)
        {
        }

        // PORTED_RVA: 0x5da5e5c
        private char[] GetEncodedSlots()
        {
            _slotsCodes[0] = '"';
            for (int i = 0; i < Description.Slots.Count; i++)
            {
                string slotId = Description.Slots[i];
                _slotsCodes[i + 1] = ModuleIndexesCodes[_slots[slotId].CurrentModuleIndex];
            }
            _slotsCodes[Description.Slots.Count + 1] = '"';
            return _slotsCodes;
        }

        // PORTED_RVA: 0x5da5108
        private void CallSlotsChanged()
        {
            SlotsChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x5da6184
        public WeaponSlot GetSlot(string id)
        {
            return _slots[id];
        }

        // PORTED_RVA: 0x5da622c
        public string GetPerkId(Player player, IArguments args)
        {
            foreach (KeyValuePair<string, WeaponSlot> pair in _slots)
            {
                string perkId = pair.Value.CurrentModule.GetPerkId(player, args);
                if (!string.IsNullOrEmpty(perkId))
                {
                    return perkId;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5da6538
        public string GetStringSlots()
        {
            char[] encoded = GetEncodedSlots();
            return new string(encoded, 1, encoded.Length - 2);
        }
    }
}

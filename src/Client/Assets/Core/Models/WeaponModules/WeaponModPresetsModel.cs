// PORTED_CLASS: Assets.Core.Models.WeaponModules.WeaponModPresetsModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.WeaponSlots;
using Client.Models.References;

namespace Assets.Core.Models.WeaponModules
{
    public class WeaponModPresetsModel : IModel, ISerializableObject
    {
        private readonly Dictionary<string, WeaponModulesPreset> _presets;

        // PORTED_RVA: 0x5b76b74
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5b75b4c
        public WeaponModPresetsModel(References references, IDictionary<string, object> initNode)
        {
            _presets = new Dictionary<string, WeaponModulesPreset>();
            Descriptions<InventoryStackDescription> inventoryStacks = references.InventoryStacks;
            foreach (KeyValuePair<string, object> pair in initNode)
            {
                WeaponInventoryStackDescription stackDescription = (WeaponInventoryStackDescription)inventoryStacks[pair.Key];
                WeaponModulesPreset preset = new WeaponModulesPreset(stackDescription, references.WeaponSlots, pair.Value.ToString());
                _presets.Add(pair.Key, preset);
            }
        }

        // PORTED_RVA: 0x5b76220
        public WeaponInventoryStack ApplyPreset(WeaponInventoryStack stack)
        {
            if (_presets.TryGetValue(stack.Id, out WeaponModulesPreset preset))
            {
                preset.Apply(stack);
            }

            return stack;
        }

        // PORTED_RVA: 0x5b762dc
        public bool HasPreset(WeaponInventoryStack stack)
        {
            return _presets.ContainsKey(stack.Id);
        }

        // PORTED_RVA: 0x5b76344
        public bool CheckWarningsForSetModules(Player player, WeaponInventoryStack stack)
        {
            if (!_presets.TryGetValue(stack.Id, out WeaponModulesPreset preset))
            {
                return false;
            }

            foreach (KeyValuePair<string, WeaponSlot> slot in stack.Slots)
            {
                if (preset.Slots.TryGetValue(slot.Key, out string moduleId) &&
                    slot.Value.CurrentModule.Id != moduleId &&
                    !stack.CheckSetModule(player, slot.Key, slot.Value.CurrentModule.Id))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5b7672c
        public string GetSavedModule(string weapon, string slotId)
        {
            return _presets.TryGetValue(weapon, out WeaponModulesPreset preset) ? preset.GetModule(slotId) : "empty";
        }

        // PORTED_RVA: 0x5b76824
        public void SavePreset(WeaponInventoryStack stack, GameManager manager)
        {
            _presets[stack.Id] = new WeaponModulesPreset(stack, manager);
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5b76b7c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasAny = false;
            foreach (KeyValuePair<string, WeaponModulesPreset> pair in _presets)
            {
                if (hasAny)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue(pair.Key, pair.Value.SerializedValue);
                hasAny = true;
            }

            writer.WriteDictionaryEnd();
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.WeaponModules.WeaponModulesPreset
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponSlots;

namespace Assets.Core.Models.WeaponModules
{
    internal class WeaponModulesPreset
    {
        private readonly string _codedSlots;

        public Dictionary<string, string> Slots { get; }

        // PORTED_RVA: 0x5b77608
        public string SerializedValue => _codedSlots;

        // PORTED_RVA: 0x5b75f98
        public WeaponModulesPreset(WeaponInventoryStackDescription weaponDescription, Descriptions<WeaponSlotDescription> weaponSlots, string codedSlots)
        {
            Slots = new Dictionary<string, string>();
            for (int i = 0; i < weaponDescription.Slots.Count; i++)
            {
                string slotId = weaponDescription.Slots[i];
                WeaponSlotDescription slotDescr = weaponSlots[slotId];
                if (i < codedSlots.Length)
                {
                    int moduleIndex = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".IndexOf(codedSlots[i]);
                    Slots.Add(slotId, slotDescr.Modules[moduleIndex]);
                }
                else
                {
                    Slots.Add(slotId, slotDescr.DefaultModule);
                }
            }

            _codedSlots = codedSlots;
        }

        // PORTED_RVA: 0x5b76974
        public WeaponModulesPreset(WeaponInventoryStack stack, GameManager manager)
        {
            Slots = new Dictionary<string, string>();
            for (int i = 0; i < stack.Description.Slots.Count; i++)
            {
                string slotId = stack.Description.Slots[i];
                WeaponSlot slot = stack.GetSlot(slotId);
                if (slot.Description.HasDuplicatedModuleInSharedSlots(stack, slot.CurrentModule.Id))
                {
                    slot.SetModule(manager.References.WeaponModules[slot.Description.DefaultModule]);
                }

                Slots.Add(slotId, slot.CurrentModule.Id);
            }

            _codedSlots = stack.GetStringSlots();
        }

        // PORTED_RVA: 0x5b762bc
        public void Apply(WeaponInventoryStack stack)
        {
            stack.SetModules(Slots);
        }

        // PORTED_RVA: 0x5b767cc
        public string GetModule(string slotId)
        {
            return Slots[slotId];
        }
    }
}

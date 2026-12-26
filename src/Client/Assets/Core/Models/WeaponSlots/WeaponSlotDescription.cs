// PORTED_CLASS: Assets.Core.Models.WeaponSlots.WeaponSlotDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponModules;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.WeaponSlots
{
    public class WeaponSlotDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly HashSet<string> _modulesSet;

        public string DefaultModule { get; }
        public IList<string> Modules { get; }
        public IList<string> SharedSlots { get; }
        public bool Hidden { get; }

        // PORTED_RVA: 0x5b7539c
        public WeaponSlotDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Hidden = descrNode.GetBool("hidden");
            DefaultModule = descrNode.GetString("default");
            Modules = descrNode.GetStringList("modules");
            SharedSlots = descrNode.GetStringList("shared_slots");
            _modulesSet = new HashSet<string>(Modules);
        }

        // PORTED_RVA: 0x5b7553c
        public bool HasDuplicatedModuleInSharedSlots(WeaponInventoryStack stack, string moduleId)
        {
            if (SharedSlots.Count == 0)
            {
                return false;
            }

            return SharedSlots.Select(stack.GetSlot).All(sharedSlot => sharedSlot.CurrentModule.Id == moduleId);
        }

        // PORTED_RVA: 0x5b75738
        public bool HasIncompatibleModuleInSharedSlots(References references, WeaponInventoryStack stack, string moduleId)
        {
            WeaponModuleDescription moduleDescription = references.WeaponModules[moduleId];
            return stack.Slots.Any(slot =>
                slot.Key != Id &&
                (moduleDescription.IncompatibleModules.Contains(slot.Key) ||
                 references.WeaponModules[slot.Value.CurrentModule.Id].IncompatibleModules.Contains(moduleId)));
        }

        // PORTED_RVA: 0x5b75898
        public bool ContainsModule(string moduleId)
        {
            return _modulesSet.Contains(moduleId);
        }
    }
}

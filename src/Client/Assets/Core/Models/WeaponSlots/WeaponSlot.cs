// PORTED_CLASS: Assets.Core.Models.WeaponSlots.WeaponSlot
using Assets.Core.Models.WeaponModules;
using Client.Models.References;

namespace Assets.Core.Models.WeaponSlots
{
    public class WeaponSlot
    {
        private readonly WeaponSlotDescription _description;
        private readonly int _defaultModuleIndex;
        private int _currentModuleIndex;

        // PORTED_RVA: 0x5b75238
        public WeaponSlotDescription Description => _description;

        // PORTED_RVA: 0x5b75240
        public int CurrentModuleIndex => _currentModuleIndex;

        // PORTED_RVA: 0x5b75248
        public bool IsModified => _currentModuleIndex != _defaultModuleIndex;

        // PORTED_RVA: 0x5b75258
        public WeaponModuleDescription CurrentModule
        {
            get
            {
                string moduleId = _currentModuleIndex < 0 ? _description.DefaultModule : _description.Modules[_currentModuleIndex];
                return References.Instance.WeaponModules[moduleId];
            }
        }

        // PORTED_RVA: 0x5b75080
        public WeaponSlot(WeaponSlotDescription description, int moduleIndex)
        {
            _description = description;
            _defaultModuleIndex = _description.Modules.IndexOf(_description.DefaultModule);
            _currentModuleIndex = moduleIndex >= 0 ? moduleIndex : _defaultModuleIndex;
        }

        // PORTED_RVA: 0x5b75174
        public void SetModule(WeaponModuleDescription module)
        {
            _currentModuleIndex = _description.Modules.IndexOf(module.Id);
        }
    }
}

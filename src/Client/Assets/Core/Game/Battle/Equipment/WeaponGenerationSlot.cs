// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    [global::System.Serializable]
    public class WeaponGenerationSlot
    {
        public string SlotId;
        public bool SecondWeapon;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule> Modules = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule>();

        // PORTED_RVA: 0x4ab3904
        public global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule GetModule(string moduleId)
        {
            foreach (var module in Modules)
            {
                if (module.ModuleId == moduleId)
                {
                    return module;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4ab6944
        public WeaponGenerationSlot()
        {
        }
    }
}

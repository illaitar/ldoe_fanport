// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationWeapon
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    [global::System.Serializable]
    public class WeaponGenerationWeapon : global::UnityEngine.ISerializationCallbackReceiver
    {
        public string WeaponId;
        public bool IsSkinnedMeshRenderer;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule> DefaultModules = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule>();
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot> Slots = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot>();
        private global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot> _slotsDict = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot>();

        // PORTED_RVA: 0x4ab6afc
        public void OnAfterDeserialize()
        {
            foreach (var slot in Slots)
            {
                _slotsDict[slot.SlotId] = slot;
            }
        }

        // PORTED_RVA: 0x4ab6c5c
        public global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot GetSlot(string slotId)
        {
            return _slotsDict[slotId];
        }

        // PORTED_RVA: 0x4ab6cb4
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x4ab6cb8
        public WeaponGenerationWeapon()
        {
        }
    }
}

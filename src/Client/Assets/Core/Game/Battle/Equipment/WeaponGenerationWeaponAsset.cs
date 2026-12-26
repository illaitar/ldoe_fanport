// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationWeaponAsset
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class WeaponGenerationWeaponAsset : global::UnityEngine.ScriptableObject, global::UnityEngine.ISerializationCallbackReceiver
    {
        public string WeaponId;
        public bool IsSkinnedMeshRenderer;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule> DefaultModules = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModule>();
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot> Slots = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot>();
        private global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot> _slotsDict = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot>();

        // PORTED_RVA: 0x4ab6de8
        public void OnAfterDeserialize()
        {
            foreach (var slot in Slots)
            {
                _slotsDict[slot.SlotId] = slot;
            }
        }

        // PORTED_RVA: 0x4ab389c
        public bool TryGetSlot(string slotId, out global::Assets.Core.Game.Battle.Equipment.WeaponGenerationSlot slot)
        {
            return _slotsDict.TryGetValue(slotId, out slot);
        }

        // PORTED_RVA: 0x4ab6f48
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x4ab6f4c
        public WeaponGenerationWeaponAsset()
        {
        }
    }
}

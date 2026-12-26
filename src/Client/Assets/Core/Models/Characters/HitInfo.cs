// PORTED_CLASS: Assets.Core.Models.Characters.HitInfo
using System;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.Characters
{
    public sealed class HitInfo
    {
        public HitSource HitSource { get; private set; }
        public HitElementalArmorModifier HitElementalArmorModifier { get; private set; }
        public bool IsManualSelected { get; private set; }
        public ValueTuple<Vector3, int, bool> AdditionalInfo { get; private set; }
        public ValueTuple<CharacterModel, WeaponDescription, WeaponInventoryStack> HitOwner { get; private set; }
        public string OverrideWeaponIdForAnalytic { get; private set; }

        // PORTED_RVA: 0x5e3e318
        public HitInfo()
        {
            Set(HitSource.None, Vector3.zero, -1, false, null, null, HitElementalArmorModifier.Unmodified, false, null, null);
        }

        // PORTED_RVA: 0x5e44f64
        public void Set(
            HitSource hitSource,
            Vector3 hitPosition,
            int hitState,
            bool isCriticalHit,
            CharacterModel hitCharacter,
            WeaponDescription hitWeapon,
            HitElementalArmorModifier hitElementalArmorModifier,
            bool isManualSelected,
            WeaponInventoryStack weaponStack = null,
            string overrideWeaponIdForAnalytic = null)
        {
            HitSource = hitSource;
            HitElementalArmorModifier = hitElementalArmorModifier;
            IsManualSelected = isManualSelected;
            AdditionalInfo = new ValueTuple<Vector3, int, bool>(hitPosition, hitState, isCriticalHit);
            HitOwner = new ValueTuple<CharacterModel, WeaponDescription, WeaponInventoryStack>(hitCharacter, hitWeapon, weaponStack);
            OverrideWeaponIdForAnalytic = overrideWeaponIdForAnalytic;
        }

        // PORTED_RVA: 0x5e44684
        public void SetStraight(HitSource hitSource)
        {
            HitSource = hitSource;
            HitElementalArmorModifier = HitElementalArmorModifier.Unmodified;
            IsManualSelected = false;
            AdditionalInfo = new ValueTuple<Vector3, int, bool>(Vector3.zero, -1, false);
            HitOwner = default;
            OverrideWeaponIdForAnalytic = null;
        }

        // PORTED_RVA: 0x5e41aa0
        public void ResetHitOwner()
        {
            HitOwner = default;
            OverrideWeaponIdForAnalytic = null;
            IsManualSelected = false;
        }
    }
}

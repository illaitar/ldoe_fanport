// PORTED_CLASS: Assets.Core.Models.Weapon.Views.WeaponView
using System.Collections.Generic;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Models.WeaponSlots;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Weapon.Views
{
    public class WeaponView
    {
        private readonly DoublePrivate _visionRange;
        private readonly List<string> _hitSounds;
        private readonly List<string> _hitEmptySounds;
        private readonly int _overrideAttackAnimation;

        public string Id { get; }
        public string SelfSound { get; }
        public string SoundIdle { get; }
        public string PoolId { get; }
        public bool IsSteelarm { get; }
        public int CountRefill { get; }
        public Vector3 UiRotation { get; }
        public Vector3 UiOffset { get; }
        public float UiScale { get; }
        public string UiMaterialAddressablePath { get; }
        public bool HasPerk { get; }
        public string PrefabAddressables { get; }
        public Dictionary<string, KeyValuePair<float, float>> Stats { get; }
        public bool HitMarkFx { get; }
        public bool PlayWeaponSfx { get; }
        public string RicochetType { get; }
        public string OverrideBloodPrefabId { get; }

        // PORTED_RVA: 0x5b7a6a4
        public int HitSoundsCount => _hitSounds.Count;

        // PORTED_RVA: 0x5b7a6ec
        public int HitEmptySoundsCount => _hitEmptySounds.Count;

        // PORTED_RVA: 0x5b7a734
        public float VisionRange => (float)_visionRange.GetValue();

        // PORTED_RVA: 0x5b7a758
        public WeaponView(string id, IDictionary<string, object> node)
        {
            Id = id;
            PrefabAddressables = node.GetString("prefab_addressables");
            SelfSound = node.GetString("self_sound");
            SoundIdle = node.GetString("sound_idle");
            PoolId = node.GetString("pool_id");
            IsSteelarm = node.GetBool("is_steelarm");
            CountRefill = node.GetInt("count_refill");
            _visionRange = new DoublePrivate(node.GetFloat("vision_range", 5f));
            UiRotation = node.GetVector3("ui_rotation", new Vector3(0f, 130f, 0f));
            UiOffset = node.GetVector3("ui_offset");
            UiScale = node.GetFloat("ui_scale", 800f);
            UiMaterialAddressablePath = node.GetString("ui_material_addressable_path", "material_Weapons_UI");
            Stats = new Dictionary<string, KeyValuePair<float, float>>();
            IDictionary<string, object> statsNode = node.TryGetNode("stats");
            foreach (KeyValuePair<string, object> pair in statsNode)
            {
                List<float> range = statsNode.GetFloatList(pair.Key);
                Stats.Add(pair.Key, new KeyValuePair<float, float>(range[0], range[1]));
            }

            _hitSounds = node.GetStringList("hit_sounds");
            _hitEmptySounds = node.GetStringList("hit_empty_sounds");
            HasPerk = node.GetBool("has_perk");
            HitMarkFx = node.GetBool("hit_mark_fx", true);
            _overrideAttackAnimation = node.GetInt("override_attack_animation", -1);
            PlayWeaponSfx = node.GetBool("play_weapon_sfx", true);
            RicochetType = node.GetString("ricochet_type");
            OverrideBloodPrefabId = node.GetString("override_blood_prefab_id");
        }

        // PORTED_RVA: 0x5b7afcc
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5b7afd0
        public string GetHitSounds(WeaponInventoryStack stack, int hitIndex)
        {
            if (stack != null)
            {
                foreach (KeyValuePair<string, WeaponSlot> slot in stack.Slots)
                {
                    if (!string.IsNullOrEmpty(slot.Value.CurrentModule.Id))
                    {
                        WeaponModuleView moduleView = References.Instance.WeaponModuleView[slot.Value.CurrentModule.Id];
                        if (!string.IsNullOrEmpty(moduleView.CustomHitSound))
                        {
                            return moduleView.CustomHitSound;
                        }
                    }
                }
            }

            return _hitSounds[hitIndex];
        }

        // PORTED_RVA: 0x5b7b3e0
        public string GetHitEmptySounds(WeaponInventoryStack stack, int hitIndex)
        {
            if (stack != null)
            {
                foreach (KeyValuePair<string, WeaponSlot> slot in stack.Slots)
                {
                    if (slot.Value.CurrentModule != null && !string.IsNullOrEmpty(slot.Value.CurrentModule.Id))
                    {
                        WeaponModuleView moduleView = References.Instance.WeaponModuleView[slot.Value.CurrentModule.Id];
                        if (!string.IsNullOrEmpty(moduleView.CustomHitEmptySound))
                        {
                            return moduleView.CustomHitEmptySound;
                        }
                    }
                }
            }

            return _hitEmptySounds[hitIndex];
        }

        // PORTED_RVA: 0x5b7b800
        public WeaponContainer.WeaponAttackAnimation GetAttackAnimation(WeaponContainer.WeaponAttackAnimation defaultAttackAnimation)
        {
            return _overrideAttackAnimation != -1 ? (WeaponContainer.WeaponAttackAnimation)_overrideAttackAnimation : defaultAttackAnimation;
        }
    }
}
